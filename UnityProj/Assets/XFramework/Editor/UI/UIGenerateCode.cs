using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace XFramework.Editor {

    public class UIGenerateCode {

        private const string PanelComponentTemplate = @"using UnityEngine;
using UnityEngine.UI;
using XFramework;
namespace XHotfix {
    /// <summary>
    /// =======================工具生成代码，不要修改=======================
    /// </summary>
    public partial class [NAME] {
[DEFINE]
        public override void InitComponent() {
[FIND]
        }
    }
}";

        private const string PanelTemplate = @"using UnityEngine;
using UnityEngine.UI;
using XFramework;

namespace XHotfix {
    [PanelConfig(""UI/[Module]/[Name].prefab"",PanelLayer.Window)]
    public partial class [Name] : Panel {
        public override void OnInit() {
            base.OnInit();
        }
        public override void OnOpen(object param) {
            base.OnOpen(param);
        }

        public override void OnRefresh(object param) {
            base.OnRefresh(param);
        }

        public override void OnHide() {
            base.OnHide();
        }
        public override void OnDestroy() {
            base.OnDestroy();
        }
    }
}
";

        private const string PanelCsName = "{0}";
        private const string PanelComponentCsName = "{0}.Component";
        private const string FindFormat = "            {0} = FindChild<{1}>(\"{2}\");";
        private const string DefineFormat = "            private {0} {1};";
        private const string EventFormat = "\n            {0};";

        private static List<string> genPerfixs = new List<string>() {
            "trs","go","txt","img","btn","tex","sld","tog","ipt"
        };
        private static List<string> ignoePerfixs = new List<string>() {
            "item",
        };

        private static SafeDictionary<string,string> codeDefineMap = new SafeDictionary<string,string>() {
        {"trs","        protected Transform {0};" },
        {"go","         protected GameObject {0};" },
        {"txt","        protected XTextTmp {0};" },
        {"img","        protected XImage {0};" },
        {"btn","        protected XButton {0};" },
        {"tex","        protected XRawImage {0};" },
        {"sld","        protected XSlider {0};" },
        {"tog","        protected XToggle {0};" },
        {"ipt","        protected XInputField {0};" },
    };

        private static SafeDictionary<string,string> codeFindMap = new SafeDictionary<string,string>() {
        {"trs",@"            {0} = FindChild(""{1}"").transform;"  },
        {"go", @"            {0} = FindChild(""{1}"").gameObject;"  },
        {"txt",@"            {0} = FindChild<XTextTmp>(""{1}"");" },
        {"img",@"            {0} = FindChild<XImage>(""{1}"");" },
        {"btn",@"            {0} = FindChild<XButton>(""{1}"");" },
        {"tex",@"            {0} = FindChild<XRawImage>(""{1}"");" },
        {"sld",@"            {0} = FindChild<XSlider>(""{1}"");" },
        {"tog",@"            {0} = FindChild<XToggle>(""{1}"");" },
        {"ipt",@"            {0} = FindChild<XInputField>(""{1}"");" },

        };

        private static SafeDictionary<string,string> codeEventMap = new SafeDictionary<string,string>() {
            {"btn",@"            {0}.AddOnClickEvent({1}OnClick);" },
            {"tog",@"            {0}.AddOnValueChange({1}OnValueChange);" },
        };



        private static StringBuilder defineBuilder;
        private static StringBuilder findBuilder;

        public const string GenerateFilePath = "Assets/XHotfix/Logic/{0}/View/{1}.cs";

        private static Dictionary<UIComponentType,string> ComponentPerfixs = new()  {
            {UIComponentType.Transform,"trs" },
            {UIComponentType.GameObject,"go" },
            {UIComponentType.XText,"txt" },
            {UIComponentType.XTextTmp,"txt" },
            {UIComponentType.XButton,"btn" },
            {UIComponentType.XImage,"img" },
            {UIComponentType.XRawImage,"tex" },
            {UIComponentType.XToggle,"tog" },
            {UIComponentType.XEmpty,"mask" },
            {UIComponentType.XList,"list" },
            {UIComponentType.XInputField,"ipt" },
            {UIComponentType.XInputFieldTmp,"ipt" },
        };

        private static Dictionary<UIComponentType,string> ComponentTypeNames = new() {
            //{UIComponentType.XInputField,"InputField" },
            //{UIComponentType.XInputFieldTmp,"TMP_InputField" },
        };


        private static string CheckFirstUper(string str) {
            if (string.IsNullOrEmpty(str)) return str;
            char[] chars = str.ToCharArray();
            chars[0] = char.ToUpper(chars[0]);
            return new string(chars);
        }



        #region Component

        public static void CreatePanelComponent(GameObject obj) {
            if (!PrefabUtility.IsAnyPrefabInstanceRoot(obj)) {
                Debug.Log("not prefab");
                return;
            }
            if (defineBuilder == null) {
                defineBuilder = new StringBuilder();
                findBuilder = new StringBuilder();
            }

            CreatePanelComponentInternal(obj);
            var compStr = PanelComponentTemplate.Replace("[NAME]",obj.name);
            compStr = compStr.Replace("[DEFINE]",defineBuilder.ToString());
            compStr = compStr.Replace("[FIND]",findBuilder.ToString());
            defineBuilder.Clear();
            findBuilder.Clear();


            var path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(obj);
            DirectoryInfo directory = new DirectoryInfo(path);
            var moduleName = directory.Parent.Name;
            var name = Path.GetFileNameWithoutExtension(path);
            string fileName = string.Format(PanelComponentCsName,name);
            path = string.Format(GenerateFilePath,moduleName,fileName);
            Debug.Log(path);
            Debug.Log(compStr);
            File.WriteAllText(path,compStr);
            AssetDatabase.Refresh();
        }

        private static void CreatePanelComponentInternal(GameObject obj) {
            FindChild(obj.transform,"");
        }

        private static string GetPerfix(string name) {
            foreach (string p in genPerfixs) {
                if (name.StartsWith(p)) return p;
            }
            return null;
        }

        private static bool CheckIgnoePerfix(string name) {
            foreach (string p in ignoePerfixs) {
                if (name.StartsWith(p)) return true;
            }
            return false;
        }

        private static void FindChild(Transform transform,string parentName) {
            var len = transform.childCount;
            if (len < 1) {
                return;
            }
            for (int i = 0; i < len; i++) {
                var go = transform.GetChild(i);
                var path = string.IsNullOrEmpty(parentName) ? go.name : parentName + "/" + go.name;
                var prefix = GetPerfix(go.name);
                if (!string.IsNullOrEmpty(prefix)) {
                    var defineFormat = codeDefineMap[prefix];
                    defineBuilder.AppendLine(string.Format(defineFormat,go.name));
                    var code = codeFindMap[prefix];
                    findBuilder.AppendLine(string.Format(code,go.name,path));
                    var evn = codeEventMap[prefix];
                    if (!string.IsNullOrEmpty(evn)) {
                        findBuilder.AppendLine(string.Format(evn,go.name,CheckFirstUper(go.name)));
                    }
                }
                if (CheckIgnoePerfix(go.name)) continue;
                FindChild(go.transform,path);

            }
        }


        #endregion





        #region Panel

        public static void CreatePanelScript(GameObject obj) {
            if (!PrefabUtility.IsAnyPrefabInstanceRoot(obj)) {
                Debug.Log("not prefab");
                return;
            }

            var path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(obj);
            DirectoryInfo directory = new(path);
            var moduleName = directory.Parent.Name;
            var name = Path.GetFileNameWithoutExtension(path);
            //string fileName = string.Format(PanelCsName,name);
            path = string.Format(GenerateFilePath,moduleName,name);
            Debug.Log(path);
            CreatePanelScriptInternal(moduleName,obj.name,path);
        }


        public static void CreatePanelScriptInternal(string module,string name,string path) {
            var str = PanelTemplate.Replace("[Module]",module);
            str = str.Replace("[Name]",name);
            if (File.Exists(path)) {
                if (EditorUtility.DisplayDialog("tips","是否覆盖现有文件","yes","no")) {
                    File.WriteAllText(path,str);
                }
            } else {
                File.WriteAllText(path,str);
            }
            AssetDatabase.Refresh();
        }
        #endregion
    }
}