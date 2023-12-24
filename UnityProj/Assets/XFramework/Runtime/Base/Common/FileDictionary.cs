using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace XFramework {
    /// <summary>
    /// https://github.com/leinlin/FileDictionary
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public unsafe class FileDictionary<TKey, TValue> : IDictionary<TKey,TValue>
         where TKey : IEquatable<TKey> {
        #region member

        private IFileDictionaryDelegate<TKey,TValue> funs;

        const int SIZE_COUNT = 2;
        const int MAX_CONFLIGCT_TIME = 8;
        private FileStream _fs;
        private string _fileName;
        private int _capacity = 0;
        private int _dataOffset = 0;
        private int _size = 0;

        #endregion

        ~FileDictionary() {
            if (_fs != null) {
                _fs.Flush();
                _fs.Close();
            }
        }

        #region private

        public static int FindNextPowerOfTwo(int number) {
            if (number <= 0) {
                return 1; // 最小的2幂是2^0 = 1
            }

            int result = 1;
            while (result < number) {
                result <<= 1; // 左移一位，相当于乘以2
            }

            return result;
        }

        private void Resize(int capacity) {
            _fs.Seek(0,SeekOrigin.Begin);
            // 写入capacity
            WriteInt(capacity);
            WriteInt(_size);

            int* p;
            fixed (byte* bp = FileDictionaryUtils.intBuff) {
                p = (int*)bp;
            }

            *p = -1;

            if (_dataOffset != 0) // 不是第一次resize
            {
                // 移动数据区的数据
                int endIndex = (int)_fs.Length;
                int delta = (capacity - _capacity) * 4;
                int index = endIndex;

                while (index > _dataOffset) {
                    int newIndex = index - FileDictionaryUtils.MOVE_BUFF_SIZE;
                    if (_dataOffset > newIndex) {
                        newIndex = _dataOffset;
                    }

                    int size = index - newIndex;

                    _fs.Seek(newIndex,SeekOrigin.Begin);
                    _fs.Read(FileDictionaryUtils.moveTempBuff,0,size);

                    _fs.Seek(newIndex + delta,SeekOrigin.Begin);
                    _fs.Write(FileDictionaryUtils.moveTempBuff,0,size);

                    index = newIndex;
                }

                // 把索引区的数据都读取到内存中
                byte[] oldData = new byte[4 * (_capacity + MAX_CONFLIGCT_TIME)];
                int* oldDataPoint = null;

                _fs.Seek(4 * SIZE_COUNT,SeekOrigin.Begin);
                _fs.Read(oldData,0,4 * (_capacity + MAX_CONFLIGCT_TIME));

                // 开辟空间,并把索引区数据全部改成-1
                _fs.Seek(4 * SIZE_COUNT,SeekOrigin.Begin);
                for (int i = 0; i < capacity + MAX_CONFLIGCT_TIME; i++) {
                    _fs.Write(FileDictionaryUtils.intBuff,0,4);
                }

                _dataOffset = (capacity + SIZE_COUNT + MAX_CONFLIGCT_TIME) * 4;
                int oldCapacity = _capacity;
                _capacity = capacity;
                // 重新插入 索引区数据
                fixed (byte* b = oldData) {
                    oldDataPoint = (int*)b;
                }

                for (int i = 0; i < oldCapacity + MAX_CONFLIGCT_TIME; i++) {
                    int offset = *(oldDataPoint + i);
                    ResetVal(offset);
                }
            } else {
                // 开辟空间默认值为-1
                for (int i = 0; i < capacity + MAX_CONFLIGCT_TIME; i++) {
                    _fs.Write(FileDictionaryUtils.intBuff,0,4);
                }

                _dataOffset = (capacity + SIZE_COUNT + MAX_CONFLIGCT_TIME) * 4;
                _capacity = capacity;
                _size = 0;
            }

            _fs.Flush();
        }

        private int ReadInt() {
            _fs.Read(FileDictionaryUtils.intBuff,0,4);

            int* p;
            fixed (byte* bp = FileDictionaryUtils.intBuff) {
                p = (int*)bp;
            }

            return *p;
        }

        private void WriteInt(int val) {
            int* p;
            fixed (byte* bp = FileDictionaryUtils.intBuff) {
                p = (int*)bp;
            }

            *p = val;

            _fs.Write(FileDictionaryUtils.intBuff,0,4);
        }

        private void ResetVal(int offset) {
            if (offset < 0) {
                return;
            }

            // 拿到原来的string值
            int len;
            TKey key = GetKey(offset,out len);

            DoSetVal(key,offset);
        }

        private void DoSetVal(TKey key,int offset,int resizeTime = 0) {
            // 计算CRC32 并计算出来一个索引
            int index = (int)(funs.GetHashCode(key) & (_capacity - 1));

            bool isReset = false;
            for (int i = 0; i < MAX_CONFLIGCT_TIME; i++) {
                int ii = index + i;
                if (SetVal(ii,offset)) {
                    isReset = true;
                    break;
                }
            }

            if (!isReset) {
                if (resizeTime > 4) {
                    StringBuilder sb = new StringBuilder();
                    sb.Append("hash code conflict is too high,you can change hashcode,values:");
                    for (int i = 0; i < MAX_CONFLIGCT_TIME; i++) {
                        int ii = index + i;
                        _fs.Seek((ii + SIZE_COUNT) * 4,SeekOrigin.Begin);
                        int addr = ReadInt();
                        int keyLen = 0;
                        var k = GetKey(addr,out keyLen);
                        sb.Append(k);
                        sb.Append(",");
                    }
                    sb.Append(key);
                    throw new Exception(sb.ToString());
                } else {
                    Resize(_capacity * 2);
                    resizeTime++;
                }


                DoSetVal(key,offset,resizeTime);
            }
        }

        private bool SetVal(int index,int offset) {
            _fs.Seek((index + SIZE_COUNT) * 4,SeekOrigin.Begin);
            int v = ReadInt();
            if (v < 0) {
                _fs.Seek(-4,SeekOrigin.Current);
                WriteInt(offset);
                return true;
            }

            return false;
        }

        private TKey GetKey(int offset,out int len) {
            TKey value = default(TKey);
            _fs.Seek(offset + _dataOffset,SeekOrigin.Begin);
            len = ReadInt();
            return funs.DeserializeKey(_fs,len);
        }

        private bool TryGetValue(TKey key,out TValue value,out int ofs,out int index,out int oldValueLen,out int keyLen) {
            value = default(TValue);
            ofs = 0;
            // 计算CRC32 并计算出来一个索引
            index = (int)(funs.GetHashCode(key) & (_capacity - 1));
            oldValueLen = 0;
            keyLen = 0;

            bool isFind = false;
            TKey k;
            int offset;
            for (int i = 0; i < MAX_CONFLIGCT_TIME; i++) {
                int ii = index + i;
                _fs.Seek((ii + SIZE_COUNT) * 4,SeekOrigin.Begin);
                offset = ReadInt();
                // 没有值
                if (offset < 0) {
                    return false;
                }

                k = GetKey(offset,out keyLen);
                if (k.Equals(key)) {
                    ofs = offset;
                    oldValueLen = ReadInt();
                    value = funs.DeserializeValue(_fs,oldValueLen);
                    return true;
                }
            }

            return isFind;
        }

        #endregion

        #region public

        // 文件存在就从文件里面读取 capacity，文件不存在就用capacity new 一个 文件hash表出来
        public FileDictionary(string fileName,int capacity = 1024,bool isClear = false) {
            bool fileExit = File.Exists(fileName);
            if (isClear && fileExit) {
                File.Delete(fileName);
                fileExit = false;
            }

            _fs = new FileStream(fileName,FileMode.OpenOrCreate,FileAccess.ReadWrite);
            _fileName = fileName;
            funs = FileDictionaryDelegateFactory.GetFileDictionaryDelegate<TKey,TValue>();
            if (funs == null) {
                throw new Exception(string.Format("Implement IFileDictionaryDelegate<{0}, {1}>",typeof(TKey).Name,typeof(TValue).Name));
            }

            // 文件不存在就先写入点东西
            if (!fileExit) {
                //capacity = Math.Max(1024, capacity);
                capacity = FindNextPowerOfTwo(capacity);
                Resize(capacity);
            } else {
                _capacity = ReadInt();
                _size = ReadInt();
                _dataOffset = (_capacity + SIZE_COUNT + MAX_CONFLIGCT_TIME) * 4;
            }
        }

        public void Flush() {
            _fs.Flush();
        }

        public void Close() {
            _fs.Flush();
            _fs.Close();
            _fs = null;
        }

        #endregion

        #region interface

        public IEnumerator<KeyValuePair<TKey,TValue>> GetEnumerator() {
            _fs.Seek(_dataOffset,SeekOrigin.Begin);

            for (int i = 0; i < _size; i++) {
                int len = ReadInt();
                var key = funs.DeserializeKey(_fs,len);
                len = ReadInt();
                var value = funs.DeserializeValue(_fs,len);

                yield return new KeyValuePair<TKey,TValue>(key,value);
            }
        }


        IEnumerator IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }

        public void Add(TKey key,TValue value) {
            TValue oldValue;
            int offset, index, oldValueLen, keyLen;
            bool hasValue = TryGetValue(key,out oldValue,out offset,out index,out oldValueLen,out keyLen);
            int len = 0;
            if (hasValue) {
                if (oldValue.Equals(value)) return;
            }
            int newValueLen = funs.GetValueLen(value);
            if (hasValue && oldValueLen >= newValueLen) {
                _fs.Seek(offset + _dataOffset + 4 + keyLen,SeekOrigin.Begin);
                funs.SerializeValue(_fs,value);
            } else if (hasValue) {
                offset = (int)_fs.Length - _dataOffset;

                _fs.Seek((index + SIZE_COUNT) * 4,SeekOrigin.Begin);
                WriteInt(offset);

                _fs.Seek(offset + _dataOffset,SeekOrigin.Begin);
                funs.SerializeKey(_fs,key);
                funs.SerializeValue(_fs,value);
            } else {
                ++_size;
                _fs.Seek(4,SeekOrigin.Begin);
                WriteInt(_size);
                offset = (int)_fs.Length - _dataOffset;

                _fs.Seek(offset + _dataOffset,SeekOrigin.Begin);
                funs.SerializeKey(_fs,key);
                funs.SerializeValue(_fs,value);

                DoSetVal(key,offset);
            }
        }

        public void Add(KeyValuePair<TKey,TValue> item) {
            Add(item.Key,item.Value);
        }

        public void Add(IDictionary<TKey,TValue> dict) {
            foreach (var item in dict) {
                Add(item.Key,item.Value);
            }
        }

        public void Clear() {
            _fs.Close();
            File.Delete(_fileName);
            _dataOffset = 0;
            _size = 0;

            _fs = new FileStream(_fileName,FileMode.OpenOrCreate,FileAccess.ReadWrite);
            var capacity = _capacity;
            _capacity = 0;
            Resize(capacity);
        }

        public bool Contains(KeyValuePair<TKey,TValue> item) {
            return ContainsKey(item.Key);
        }

        public void CopyTo(KeyValuePair<TKey,TValue>[] array,int arrayIndex) {
            throw new NotImplementedException();
        }

        public bool Remove(KeyValuePair<TKey,TValue> item) {
            return Remove(item.Key);
        }

        public int Count {
            get { return _size; }
        }

        public bool IsReadOnly {
            get { return false; }
        }

        public bool ContainsKey(TKey key) {
            TValue value;
            bool find = TryGetValue(key,out value);
            return find;
        }

        public bool Remove(TKey key) {
            TValue oldValue;
            int offset, index, oldLen, keyLen;
            bool hasValue = TryGetValue(key,out oldValue,out offset,out index,out oldLen,out keyLen);
            if (hasValue) {
                _fs.Seek((index + SIZE_COUNT) * 4,SeekOrigin.Begin);
                WriteInt(-1);
                _size--;
                _fs.Seek(4,SeekOrigin.Begin);
                WriteInt(_size);
            }

            return hasValue;
        }

        public bool TryGetValue(TKey key,out TValue value) {
            int ofs, index, oldLen, keyLen;
            return TryGetValue(key,out value,out ofs,out index,out oldLen,out keyLen);
        }

        public TValue this[TKey key] {
            get {
                TValue value;
                bool find = TryGetValue(key,out value);
                if (!find) {
                    value = default(TValue);
                }

                return value;
            }
            set { Add(key,value); }
        }

        public Dictionary<TKey,TValue> ToDictionary() {
            Dictionary<TKey,TValue> result = new Dictionary<TKey,TValue>(Count);
            _fs.Seek(_dataOffset,SeekOrigin.Begin);

            for (int i = 0; i < _size; i++) {
                int len = ReadInt();
                var key = funs.DeserializeKey(_fs,len);
                len = ReadInt();
                var value = funs.DeserializeValue(_fs,len);

                result.Add(key,value);
            }

            return result;
        }

        public ICollection<TKey> Keys {
            get { throw new NotImplementedException(); }
        }

        public ICollection<TValue> Values {
            get { throw new NotImplementedException(); }
        }

        #endregion
    }


    public class CRC32 {
        private static readonly uint[] table;

        static CRC32() {
            uint polynomial = 0xEDB88320;
            table = new uint[256];
            for (uint i = 0; i < 256; i++) {
                uint crc = i;
                for (int j = 0; j < 8; j++) {
                    if ((crc & 1) == 1) {
                        crc = (crc >> 1) ^ polynomial;
                    } else {
                        crc >>= 1;
                    }
                }

                table[i] = crc;
            }
        }

        public static uint Compute(byte[] bytes) {
            uint crc = 0xFFFFFFFF;
            foreach (byte b in bytes) {
                crc = (crc >> 8) ^ table[(crc ^ b) & 0xFF];
            }

            return ~crc;
        }
    }

    public unsafe static class FileDictionaryUtils {
        public static byte[] intBuff = new byte[4];

        public const int MOVE_BUFF_SIZE = 4096;

        public static byte[] moveTempBuff = new byte[MOVE_BUFF_SIZE];

        public static byte[] SerializeTempBuff = new byte[65536];

        public static void WriteInt(Stream stream,int val) {
            int* p;
            fixed (byte* bp = intBuff) {
                p = (int*)bp;
            }

            *p = val;

            stream.Write(intBuff,0,4);
        }

        public static int ReadInt(Stream stream) {
            stream.Read(intBuff,0,4);

            int* p;
            fixed (byte* bp = intBuff) {
                p = (int*)bp;
            }

            return *p;
        }

        #region int

        public static int DeserializeInt(Stream stream,int len) {
            byte[] intBuff = FileDictionaryUtils.intBuff;
            stream.Read(intBuff,0,len);

            int* intb;
            fixed (byte* b = intBuff) {
                intb = (int*)(b);
            }

            return *intb;
        }

        public static void SerializeInt(Stream stream,int value) {
            WriteInt(stream,4);

            byte[] intBuff = FileDictionaryUtils.intBuff;
            int* intb;
            fixed (byte* b = intBuff) {
                intb = (int*)(b);
                *intb = value;
            }
            stream.Write(intBuff,0,4);
        }
        #endregion

        #region byte[]
        public static byte[] DeserializeBytes(Stream stream,int len) {
            byte[] result = new byte[len];
            stream.Read(result,0,len);

            return result;
        }

        public static void SerializeBytes(Stream stream,byte[] value) {
            WriteInt(stream,value.Length);
            stream.Write(value,0,value.Length);
        }
        #endregion

        #region string

        public static string DeserializeString(Stream stream,int len) {
            var buff = SerializeTempBuff;
            if (len > SerializeTempBuff.Length) {
                buff = new byte[len];
            }

            stream.Read(buff,0,len);
            return System.Text.Encoding.UTF8.GetString(buff,0,len);
        }

        public static void SerializeString(Stream stream,string value) {
            int len = System.Text.Encoding.UTF8.GetByteCount(value);
            var buff = SerializeTempBuff;
            if (len <= SerializeTempBuff.Length) {
                System.Text.Encoding.UTF8.GetBytes(value,0,value.Length,buff,0);
                WriteInt(stream,len);
                stream.Write(buff,0,len);
            } else {
                byte[] data = System.Text.Encoding.UTF8.GetBytes(value);
                WriteInt(stream,data.Length);
                stream.Write(data,0,data.Length);
            }
        }

        #endregion

        #region string[]

        public static string[] DeserializeStringArray(Stream stream,int len) {
            byte[] data = SerializeTempBuff;

            if (len > data.Length) {
                data = new byte[len];
            }

            stream.Read(data,0,len);
            string[] result = null;
            fixed (byte* bp = data) {
                byte* p = bp;
                int count = (*(int*)p);
                p = p + 4;

                result = new string[count];

                for (int i = 0; i < count; i++) {
                    int strLen = (*(int*)p);
                    p = p + 4;
                    result[i] = System.Text.Encoding.UTF8.GetString(data,(int)(p - bp),strLen);
                    p = p + strLen;
                }
            }

            return result;
        }

        public static int GetValueLen(string[] value) {
            // string len
            int len = 4;
            for (int i = 0, imax = value.Length; i < imax; i++) {
                len += 4 + UTF8Encoding.UTF8.GetByteCount(value[i]);
            }
            return len;
        }

        public static void SerializeStringArray(Stream stream,string[] value) {
            WriteInt(stream,GetValueLen(value));
            WriteInt(stream,value.Length);

            for (int i = 0, imax = value.Length; i < imax; i++) {
                var data = System.Text.Encoding.UTF8.GetBytes(value[i]);
                WriteInt(stream,data.Length);
                stream.Write(data,0,data.Length);
            }
        }
        #endregion
    }

    public interface IFileDictionaryDelegate<TKey, TValue> {
        uint GetHashCode(TKey key);

        TValue DeserializeValue(Stream stream,int len);

        int GetValueLen(TValue value);

        void SerializeValue(Stream stream,TValue value);

        TKey DeserializeKey(Stream stream,int len);
        void SerializeKey(Stream stream,TKey value);
    }

    public class IntBytesFileDictionaryDelegate : IFileDictionaryDelegate<int,byte[]> {
        public static IntBytesFileDictionaryDelegate Default = new IntBytesFileDictionaryDelegate();
        public uint GetHashCode(int key) {
            return (uint)key * 2654435761U;
        }

        public int GetValueLen(byte[] value) {
            return value.Length;
        }

        public byte[] DeserializeValue(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeBytes(stream,len);
        }

        public void SerializeValue(Stream stream,byte[] value) {
            FileDictionaryUtils.SerializeBytes(stream,value);
        }

        public int DeserializeKey(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeInt(stream,len);
        }

        public void SerializeKey(Stream stream,int value) {
            FileDictionaryUtils.SerializeInt(stream,value);
        }
    }

    public class StringBytesFileDictionaryDelegate : IFileDictionaryDelegate<string,byte[]> {
        public static StringBytesFileDictionaryDelegate Default = new StringBytesFileDictionaryDelegate();

        public uint GetHashCode(string key) {
            var data = System.Text.Encoding.UTF8.GetBytes(key);
            return CRC32.Compute(data);
        }

        public int GetValueLen(byte[] value) {
            return value.Length;
        }

        public byte[] DeserializeValue(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeBytes(stream,len);
        }

        public void SerializeValue(Stream stream,byte[] value) {
            FileDictionaryUtils.SerializeBytes(stream,value);
        }

        string IFileDictionaryDelegate<string,byte[]>.DeserializeKey(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeString(stream,len);
        }

        public void SerializeKey(Stream stream,string value) {
            FileDictionaryUtils.SerializeString(stream,value);
        }

    }

    public class IntStringFileDictionaryDelegate : IFileDictionaryDelegate<int,string> {
        public static IntStringFileDictionaryDelegate Default = new IntStringFileDictionaryDelegate();

        public uint GetHashCode(int key) {
            return (uint)key * 2654435761U;
        }

        public int GetValueLen(string value) {
            return System.Text.Encoding.UTF8.GetByteCount(value);
        }

        public string DeserializeValue(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeString(stream,len);
        }

        public void SerializeValue(Stream stream,string value) {
            FileDictionaryUtils.SerializeString(stream,value);
        }

        public int DeserializeKey(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeInt(stream,len);
        }

        public void SerializeKey(Stream stream,int value) {
            FileDictionaryUtils.SerializeInt(stream,value);
        }
    }

    public class StringStringFileDictionaryDelegate : IFileDictionaryDelegate<string,string> {
        public static StringStringFileDictionaryDelegate Default = new StringStringFileDictionaryDelegate();

        public uint GetHashCode(string key) {
            var data = System.Text.Encoding.UTF8.GetBytes(key);
            return CRC32.Compute(data);
        }

        public int GetValueLen(string value) {
            return System.Text.Encoding.UTF8.GetByteCount(value);
        }

        public string DeserializeValue(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeString(stream,len);
        }

        public void SerializeValue(Stream stream,string value) {
            FileDictionaryUtils.SerializeString(stream,value);
        }

        public string DeserializeKey(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeString(stream,len);
        }

        public void SerializeKey(Stream stream,string value) {
            FileDictionaryUtils.SerializeString(stream,value);
        }
    }

    public class IntIntFileDictionaryDelegate : IFileDictionaryDelegate<int,int> {
        public static IntIntFileDictionaryDelegate Default = new IntIntFileDictionaryDelegate();
        public uint GetHashCode(int key) {
            return (uint)key * 2654435761U;
        }

        public int DeserializeValue(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeInt(stream,len);
        }

        public int GetValueLen(int value) {
            return 4;
        }

        public void SerializeValue(Stream stream,int value) {
            FileDictionaryUtils.SerializeInt(stream,value);
        }

        public int DeserializeKey(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeInt(stream,len);
        }

        public void SerializeKey(Stream stream,int value) {
            FileDictionaryUtils.SerializeInt(stream,value);
        }

    }

    public class IntStringArrayFileDictionaryDelegate : IFileDictionaryDelegate<int,string[]> {
        public static IntStringArrayFileDictionaryDelegate Default = new IntStringArrayFileDictionaryDelegate();
        public uint GetHashCode(int key) {
            return (uint)key * 2654435761U;
        }

        public string[] DeserializeValue(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeStringArray(stream,len);
        }

        public int GetValueLen(string[] value) {
            // string len
            int len = 4;
            for (int i = 0, imax = value.Length; i < imax; i++) {
                len += 4 + UTF8Encoding.UTF8.GetByteCount(value[i]);
            }
            return len;
        }

        public void SerializeValue(Stream stream,string[] value) {
            FileDictionaryUtils.SerializeStringArray(stream,value);
        }

        public int DeserializeKey(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeInt(stream,len);
        }

        public void SerializeKey(Stream stream,int value) {
            FileDictionaryUtils.SerializeInt(stream,value);
        }

    }

    public class StringStringArrayFileDictionaryDelegate : IFileDictionaryDelegate<string,string[]> {
        public static StringStringArrayFileDictionaryDelegate Default = new StringStringArrayFileDictionaryDelegate();
        public uint GetHashCode(string key) {
            var data = System.Text.Encoding.UTF8.GetBytes(key);
            return CRC32.Compute(data);
        }

        public string[] DeserializeValue(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeStringArray(stream,len);
        }

        public int GetValueLen(string[] value) {
            // string len
            int len = 4;
            for (int i = 0, imax = value.Length; i < imax; i++) {
                len += 4 + UTF8Encoding.UTF8.GetByteCount(value[i]);
            }
            return len;
        }

        public void SerializeValue(Stream stream,string[] value) {
            FileDictionaryUtils.SerializeStringArray(stream,value);
        }

        public string DeserializeKey(Stream stream,int len) {
            return FileDictionaryUtils.DeserializeString(stream,len);
        }

        public void SerializeKey(Stream stream,string value) {
            FileDictionaryUtils.SerializeString(stream,value);
        }
    }

    public class FileDictionaryDelegateFactory {
        public static IFileDictionaryDelegate<TKey,TValue> GetFileDictionaryDelegate<TKey, TValue>() {
            if (typeof(TKey) == typeof(int) && typeof(TValue) == typeof(byte[]))
                return (IFileDictionaryDelegate<TKey,TValue>)IntBytesFileDictionaryDelegate.Default;

            if (typeof(TKey) == typeof(string) && typeof(TValue) == typeof(byte[]))
                return (IFileDictionaryDelegate<TKey,TValue>)StringBytesFileDictionaryDelegate.Default;

            if (typeof(TKey) == typeof(string) && typeof(TValue) == typeof(string))
                return (IFileDictionaryDelegate<TKey,TValue>)StringStringFileDictionaryDelegate.Default;

            if (typeof(TKey) == typeof(string) && typeof(TValue) == typeof(string[]))
                return (IFileDictionaryDelegate<TKey,TValue>)StringStringArrayFileDictionaryDelegate.Default;

            if (typeof(TKey) == typeof(int) && typeof(TValue) == typeof(string))
                return (IFileDictionaryDelegate<TKey,TValue>)IntStringFileDictionaryDelegate.Default;

            if (typeof(TKey) == typeof(int) && typeof(TValue) == typeof(string[]))
                return (IFileDictionaryDelegate<TKey,TValue>)IntStringArrayFileDictionaryDelegate.Default;

            if (typeof(TKey) == typeof(int) && typeof(TValue) == typeof(int))
                return (IFileDictionaryDelegate<TKey,TValue>)IntIntFileDictionaryDelegate.Default;


            return null;
        }
    }

}
