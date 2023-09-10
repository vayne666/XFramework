
using System.Collections.Generic;
namespace XFramework {
    public class PatchData {
        //public List<WebFileInfo> files;
        public List<PathchFileInfo> files;
        //public string data;

        public PatchData() {
        }


        public PatchData(List<PathchFileInfo> files) {
            this.files = files;
        }

        public void Serializable() {

        }

        public void Deserializable(string data) {
            //this.data = data;
            //if (string.IsNullOrEmpty(data)) return;
            //var lines = data.Split('\n');
            //files = new List<WebFileInfo>(lines.Length);
            //foreach (var line in lines) {
            //    if (string.IsNullOrEmpty(line)) continue;
            //    var strs = line.Split('=');
            //    var name = strs[0];
            //    var size = long.Parse(strs[1]);
            //    files.Add(new WebFileInfo(name,size));
            //}
        }

        /// <summary>
        /// 名字与大小相等
        /// </summary>
        /// <param name="name"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public bool IsExitFile(string name,long size) {
            if (files == null) return false;
            foreach (var file in files) {
                if (file.name == name && file.size == size) {
                    return true;
                }
            }
            return false;
        }

        public bool IsExitFile(string name,string hash) {
            if (files == null) return false;
            foreach (var file in files) {
                if (file.name == name && file.hash == hash) {
                    return true;
                }
            }
            return false;
        }


        public PathchFileInfo GetFileInfoByName(string name) {
            if (files != null) {
                foreach (var item in files) {
                    if (item.name == name) return item;
                }
            }
            return null;
        }

        public PathchFileInfo GetFileInfoByHash(string hash) {
            if (files != null) {
                foreach (var item in files) {
                    if (item.hash == hash) return item;
                }
            }
            return null;
        }

    }

    public class PathchFileInfo {
        public string name;
        public string hash;
        public long size;

        public PathchFileInfo() {

        }
        public PathchFileInfo(string name,string hash,long size) {
            this.name = name;
            this.hash = hash;
            this.size = size;
        }
    }
}


