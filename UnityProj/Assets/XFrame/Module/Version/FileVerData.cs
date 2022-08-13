
namespace XFrame {
    public class FileVerData {
        public string name;
        public string md5;
        public int version;
        public int size;

        public void Serializable(ByteBuff byteBuff) {
            byteBuff.WriteString(name);
            byteBuff.WriteString(md5);
            byteBuff.WriteInt(version);
            byteBuff.WriteInt(size);
        }

        public void Deserializable(ByteBuff byteBuff) {
            name = byteBuff.ReadString();
            md5 = byteBuff.ReadString();
            version = byteBuff.ReadInt();
            size = byteBuff.ReadInt();
        }
    }
}
