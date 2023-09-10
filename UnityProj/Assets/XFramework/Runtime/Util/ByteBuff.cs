using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace XFramework {

    public class ByteBuff : IDisposable {
        public MemoryStream memoryStream;
        public byte[] Bytes => memoryStream.GetBuffer();

        public long Position {
            get { return memoryStream.Position; }
            set { memoryStream.Position = value; }
        }

        public ByteBuff() {
            memoryStream = new MemoryStream();
        }

        public ByteBuff(byte[] data) {
            memoryStream = new MemoryStream(data);
        }

        public ByteBuff(MemoryStream stream) {
            memoryStream = stream;
        }

        public void WriteByte(byte value) {
            memoryStream.WriteByte(value);
        }

        public void WriteBool(bool value) {
            WriteByte((byte)(value ? 1 : 0));
        }

        public void WriteUshort(ushort value) {
            var bytes = BitConverter.GetBytes(value);
            memoryStream.Write(bytes);
        }

        public void WriteInt(int value) {
            var bytes = BitConverter.GetBytes(value);
            memoryStream.Write(bytes);
        }

        public void WriteFloat(float value) {
            var bytes = BitConverter.GetBytes(value);
            memoryStream.Write(bytes);
        }

        public void WriteLong(long value) {
            var bytes = BitConverter.GetBytes(value);
            memoryStream.Write(bytes);
        }

        public void WriteString(string value) {
            if (string.IsNullOrEmpty(value)) {
                WriteInt(0);
            } else {
                var bytes = Encoding.UTF8.GetBytes(value);
                WriteInt(bytes.Length);
                memoryStream.Write(bytes);
            }
        }

        public void WriteVector2(float x,float y) {
            WriteFloat(x);
            WriteFloat(y);
        }

        public void WriteVector3(float x,float y,float z) {
            WriteFloat(x);
            WriteFloat(y);
            WriteFloat(z);
        }

        public void WriteByteArray(byte[] values) {
            memoryStream.Write(values,0,values.Length);
        }

        public void WriteBoolArray(bool[] values) {
            if (values == null) {
                WriteUshort(Convert.ToUInt16(0));
            } else {
                WriteUshort(Convert.ToUInt16(values.Length));
                for (int i = 0; i < values.Length; i++) {
                    WriteBool(values[i]);
                }
            }
        }

        public void WriteIntArray(int[] values) {
            if (values == null) {
                WriteUshort(Convert.ToUInt16(0));
            } else {
                WriteUshort(Convert.ToUInt16(values.Length));
                for (int i = 0; i < values.Length; i++) {
                    WriteInt(values[i]);
                }
            }
        }

        public void WriteFloatArray(float[] values) {
            if (values == null) {
                WriteUshort(Convert.ToUInt16(0));
            } else {
                WriteUshort(Convert.ToUInt16(values.Length));
                for (int i = 0; i < values.Length; i++) {
                    WriteFloat(values[i]);
                }
            }
        }

        public void WriteLongArray(long[] values) {
            if (values == null) {
                WriteUshort(Convert.ToUInt16(0));
            } else {
                WriteUshort(Convert.ToUInt16(values.Length));
                for (int i = 0; i < values.Length; i++) {
                    WriteLong(values[i]);
                }
            }
        }

        public void WriteStringArray(string[] values) {
            if (values == null) {
                WriteUshort(Convert.ToUInt16(0));
            } else {
                WriteUshort(Convert.ToUInt16(values.Length));
                for (int i = 0; i < values.Length; i++) {
                    WriteString(values[i]);
                }
            }
        }

        public int ReadByte() {
            return memoryStream.ReadByte();
        }

        public bool ReadBool() {
            return memoryStream.ReadByte() == 1;
        }

        public short ReadShort() {
            Span<byte> temp = stackalloc byte[2];
            memoryStream.Read(temp);
            return BitConverter.ToInt16(temp);
        }

        public ushort ReadUshort() {
            Span<byte> temp = stackalloc byte[2];
            memoryStream.Read(temp);
            return BitConverter.ToUInt16(temp);
        }

        public int ReadInt() {
            Span<byte> temp = stackalloc byte[4];
            memoryStream.Read(temp);
            return BitConverter.ToInt32(temp);
        }

        public float ReadFloat() {
            Span<byte> temp = stackalloc byte[4];
            memoryStream.Read(temp);
            return BitConverter.ToSingle(temp);
        }

        public long ReadLong() {
            Span<byte> temp = stackalloc byte[8];
            memoryStream.Read(temp);
            return BitConverter.ToInt64(temp);
        }

        public string ReadString() {
            var len = ReadInt();
            if (len == 0) return string.Empty;
            Span<byte> temp = stackalloc byte[len];
            memoryStream.Read(temp);
            return Encoding.UTF8.GetString(temp);
        }

        public bool[] ReadBoolArray() {
            var len = ReadUshort();
            if (len == 0) return null;
            bool[] values = new bool[len];
            for (int i = 0; i < len; i++) {
                values[i] = ReadBool();
            }
            return values;
        }

        public int[] ReadIntArray() {
            var len = ReadUshort();
            if (len == 0) return null;
            int[] values = new int[len];
            for (int i = 0; i < len; i++) {
                values[i] = ReadInt();
            }
            return values;
        }

        public float[] ReadFloatArray() {
            var len = ReadUshort();
            if (len == 0) return null;
            float[] values = new float[len];
            for (int i = 0; i < len; i++) {
                values[i] = ReadInt();
            }
            return values;
        }

        public long[] ReadLongArray() {
            var len = ReadUshort();
            if (len == 0) return null;
            long[] values = new long[len];
            for (int i = 0; i < len; i++) {
                values[i] = ReadLong();
            }
            return values;
        }

        public string[] ReadStringArray() {
            var len = ReadUshort();
            if (len == 0) return null;
            string[] values = new string[len];
            for (int i = 0; i < len; i++) {
                values[i] = ReadString();
            }
            return values;
        }

        public Vector2 ReadVector2() {
            return new Vector2(ReadFloat(),ReadFloat());
        }

        public Vector2 ReadVector3() {
            return new Vector3(ReadFloat(),ReadFloat(),ReadFloat());
        }

        public void Dispose() {
            memoryStream.Dispose();
        }
    }
}