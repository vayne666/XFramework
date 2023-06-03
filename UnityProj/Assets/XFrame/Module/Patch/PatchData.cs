
using System.Runtime.Serialization;

namespace XFrame {
    public class PatchData {
        public string name;
        public string hash;
        public int version;
        public int size;

        public void Serializable(ByteBuff byteBuff) {
            byteBuff.WriteString(name);
            byteBuff.WriteString(hash);
            byteBuff.WriteInt(version);
            byteBuff.WriteInt(size);
        }

        public void Deserializable(ByteBuff byteBuff) {
            name = byteBuff.ReadString();
            hash = byteBuff.ReadString();
            version = byteBuff.ReadInt();
            size = byteBuff.ReadInt();
        }
    }
}


