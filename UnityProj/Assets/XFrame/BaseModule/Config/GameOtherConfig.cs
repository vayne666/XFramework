using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XFrame {
    public class GameOtherConfig : Singleton<GameOtherConfig> {

        Dictionary<string,string> datas = new();


        public string this[string index] {
            get => GetValue(index);
        }

        /// <summary>
        /// 是否审核中
        /// </summary>
        public bool IsReview => GetBool("review");
        public void SetData(string text) {
            if (string.IsNullOrEmpty(text)) {
                datas = JsonUtil.ToObject<Dictionary<string,string>>(text);
            }

        }
        public string GetValue(string key) {
            string res = string.Empty;
            datas.TryGetValue(key,out res);
            return res;
        }
        public bool GetBool(string key) {
            var t = this[key];
            if (string.IsNullOrEmpty(t)) { return false; }
            bool.TryParse(t,out bool b);
            return b;
        }
        public int GetInt(string key) {
            var t = this[key];
            if (string.IsNullOrEmpty(t)) { return 0; }
            int.TryParse(t,out int i);
            return i;
        }
    }
}
