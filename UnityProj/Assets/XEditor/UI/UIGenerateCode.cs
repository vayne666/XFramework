using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
namespace XEditor {
    public class UIGenerateCode {

        static readonly string template = @"/// <summary>
/// =======================工具生成代码，不要修改======================= 
/// </summary>
public partial class [NAME] {

[DEFINE]
    public override void InitComponent() {
[FIND]
    }

}";

        static Dictionary<string, string> name2Type = new Dictionary<string, string>() {
        {"trs","Transform {0};" },
        {"go","GameObject {0};" },
        {"txt","XText {0};" },
        {"img","Image {0};" },
        {"btn","XButton {0};" },
        {"tex","RImage {0};" },
        {"sld","Slider {0};" },
        {"tog","Toggle {0};" },
        {"ipt","TMP_InputField {0};" },
    };

        static Dictionary<string, string> codeMap = new Dictionary<string, string>() {
        {"trs",@"{0} = FindChild(""{1}"").transform;"  },
        {"go", @"{0} = FindChild(""{1}"").gameObject;"  },
        {"txt",@"{0} = FindChild<TextMeshProUGUI>(""{1}"");" },
        {"img",@"{0} = FindChild<Image>(""{1}"");" },
        {"btn",@"{0} = FindChild<VButton>(""{1}"");" },
        {"tex",@"{0} = FindChild<RImage>(""{1}"");" },
        {"sld",@"{0} = FindChild<Slider>(""{1}"");" },
        {"tog",@"{0} = FindChild<Toggle>(""{1}"");" },
        {"ipt",@"{0} = FindChild<TMP_InputField>(""{1}"");" },
    };

        static List<string> genPerfixs = new List<string>() {
            "trs","go","txt","img","btn","tex","sld","tog","ipt"
        };

        static StringBuilder define;
        static StringBuilder find;

        public static string GenerateCode(GameObject obj) {
            if (obj == null) return string.Empty;
            if (!PrefabUtility.IsAnyPrefabInstanceRoot(obj)) {
                Debug.Log("not prefab root");
            }

            Debug.Log("ccccccccccccc");


            return string.Empty;
        }

        public static string CreateFindComp(GameObject obj) {

            return string.Empty;
        }

        private static void FindChild(Transform transform, string parentName) {
            var len = transform.childCount;
            if (len < 1) {
                return;
            }
            for (int i = 0; i < len; i++) {
                var go = transform.GetChild(i);
                var path = string.IsNullOrEmpty(parentName) ? go.name : parentName + "/" + go.name;
                var perfix = CheckPerfix(go.name);
                if (perfix != null) {
                }
                FindChild(go.transform, path);
            }

        }

        private static string CheckPerfix(string name) {
            foreach (string p in genPerfixs) {
                if (name.StartsWith(p)) return p;
            }
            return null;
        }
    }
}