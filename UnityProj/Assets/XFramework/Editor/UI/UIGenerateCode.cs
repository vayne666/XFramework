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
using XFrame;

namespace XFramework {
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

        private static Dictionary<string,string> name2Type = new Dictionary<string,string>() {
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

        private static Dictionary<string,string> codeMap = new Dictionary<string,string>() {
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

        private static List<string> genPerfixs = new List<string>() {
            "trs","go","txt","img","btn","tex","sld","tog","ipt"
        };

        private static StringBuilder defineBuilder;
        private static StringBuilder findBuilder;

        public const string GenerateFilePath = "Assets/XHotfix/Logic/{0}/View/{1}.cs";

        public static string GenerateCode(GameObject obj) {
            if (obj == null) return string.Empty;
            if (!PrefabUtility.IsAnyPrefabInstanceRoot(obj)) {
                Debug.Log("not prefab root");
            }

            Debug.Log("ccccccccccccc");

            return string.Empty;
        }

        public static void GenerateCode(UIComponentGenerate generate,bool isSave = false) {
            var str = GenerateCodeInternal(generate);
            Debug.Log(str);
            if (isSave) {
                if (!PrefabUtility.IsAnyPrefabInstanceRoot(generate.gameObject)) {
                    Debug.Log("not prefab root");
                    GUIUtility.systemCopyBuffer = str;
                } else {
                    var path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(generate.gameObject);
                    DirectoryInfo directory = new DirectoryInfo(path);
                    var moduleName = directory.Parent.Name;
                    var name = Path.GetFileNameWithoutExtension(path);
                    string fileName = string.Format(PanelComponentCsName,name);
                    path = string.Format(GenerateFilePath,moduleName,fileName);
                    Debug.Log(path);
                    File.WriteAllText(path,str);
                    AssetDatabase.Refresh();
                }
            } else {
                GUIUtility.systemCopyBuffer = str;
            }
        }

        public static string GenerateCodeInternal(UIComponentGenerate generate) {
            if (generate == null) return string.Empty;
            var name = generate.name;
            if (defineBuilder == null) {
                defineBuilder = new StringBuilder();
                findBuilder = new StringBuilder();
            }

            FindChild(generate.transform,"");
            var compStr = PanelComponentTemplate.Replace("[NAME]",name);
            compStr = compStr.Replace("[DEFINE]",defineBuilder.ToString());
            compStr = compStr.Replace("[FIND]",findBuilder.ToString());
            //var compStr = string.Format(PanelComponentTemplate,name,defineBuilder.ToString(),findBuilder.ToString());
            defineBuilder.Clear();
            findBuilder.Clear();
            return compStr;
        }

        private static void FindChild(Transform transform,string parentName) {
            var len = transform.childCount;
            if (len < 1) {
                return;
            }
            for (int i = 0; i < len; i++) {
                var go = transform.GetChild(i);
                var path = string.IsNullOrEmpty(parentName) ? go.name : parentName + "/" + go.name;
                if (go.GetComponent<UIComponentGenerate>() != null) continue;
                if (go.TryGetComponent<UIComponent>(out var uiComp)) {
                    string deine = string.Empty;
                    var code = GetFindCode(go.name,path,uiComp,out deine);
                    defineBuilder.AppendLine(deine);
                    findBuilder.AppendLine(code);
                }
                FindChild(go.transform,path);
            }
        }

        private static string CheckPerfix(string name) {
            foreach (string p in genPerfixs) {
                if (name.StartsWith(p)) return p;
            }
            return null;
        }

        //static List<string> genPerfixs = new List<string>() {
        //    "trs","go","txt","img","btn","tex","sld","tog","ipt"
        //};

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

        private static string GetFindCode(string name,string path,UIComponent component,out string defineCode) {
            UIComponentType componentType = component.type;
            string perFix = ComponentPerfixs[componentType];
            string fieldName = string.Empty;
            string realName = string.Empty;
            string typeNmae = string.Empty;
            if (!ComponentTypeNames.TryGetValue(componentType,out typeNmae)) {
                typeNmae = componentType.ToString();
            }
            if (name.StartsWith(perFix)) {
                fieldName = name;
                realName = name.Substring(perFix.Length);
            } else {
                realName = name;
                fieldName = perFix + CheckFirstUper(name);
            }
            defineCode = string.Format(DefineFormat,typeNmae,fieldName);
            var findCode = string.Format(FindFormat,fieldName,typeNmae,path);
            if (!component.isBindEvent) return findCode;
            switch (componentType) {
                case UIComponentType.Transform:
                    break;

                case UIComponentType.GameObject:
                    break;

                case UIComponentType.XText:
                    break;

                case UIComponentType.XTextTmp:
                    break;

                case UIComponentType.XButton:
                    findCode += string.Format(EventFormat,$"{fieldName}.AddOnClickEvent({realName}OnClick)");
                    //findCode += $"{fieldName}.AddOnClickEvent({realName}OnClick);";
                    break;

                case UIComponentType.XImage:
                    break;

                case UIComponentType.XRawImage:
                    break;

                case UIComponentType.XToggle:
                    findCode += $"\n{fieldName}.AddOnValueChange({realName}OnValueChange);";
                    break;

                case UIComponentType.XEmpty:
                    break;

                case UIComponentType.XList:
                    break;

                case UIComponentType.XInputField:
                    break;

                case UIComponentType.XInputFieldTmp:
                    break;
            }

            return findCode;
        }

        private static string CheckFirstUper(string str) {
            if (string.IsNullOrEmpty(str)) return str;
            char[] chars = str.ToCharArray();
            chars[0] = char.ToUpper(chars[0]);
            return new string(chars);
        }

        public static void CreatePanelComponent() {
        }

        public static void CreatePanelScript(UIComponentGenerate generate) {
            if (!PrefabUtility.IsAnyPrefabInstanceRoot(generate.gameObject)) {
                Debug.Log("not prefab");
                return;
            }

            var path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(generate.gameObject);
            DirectoryInfo directory = new DirectoryInfo(path);
            var moduleName = directory.Parent.Name;
            var name = Path.GetFileNameWithoutExtension(path);
            //string fileName = string.Format(PanelCsName,name);
            path = string.Format(GenerateFilePath,moduleName,name);
            Debug.Log(path);
            CreatePanelScriptInternal(moduleName,generate.name,path);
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
    }
}