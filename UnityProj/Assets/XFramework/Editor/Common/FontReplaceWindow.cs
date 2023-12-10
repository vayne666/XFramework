using TMPro;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace XFramework.Editor {
    public class FontReplaceWindow {
        public TMP_FontAsset oldFont;
        public TMP_FontAsset newFont;




        [Button("ReplaceSeleted",ButtonSizes.Large)]
        public void ReplaceSeleted() {
            //AssetDatabase.FindAssets("t:prefab",)
        }

        [Button("ReplaceAll",ButtonSizes.Large)]
        public void ReplaceAll() {
        }



        private void ReplaceGameobject(GameObject go) {
            if (go == null) return;
            TextMeshProUGUI comp = go.GetComponent<XText>();
            if (ReplaceItem(comp)) return;
            comp = go.GetComponent<TextMeshProUGUI>();
            if (ReplaceItem(comp)) return;
            TMP_InputField tmp = go.GetComponent<TMP_InputField>();
            ReplaceItem(tmp);
        }

        private bool ReplaceItem(TextMeshProUGUI tmp) {
            if (tmp != null) {
                if (tmp.font.name == oldFont.name) {
                    tmp.font = newFont;
                    return true;
                }
            }
            return false;
        }

        private bool ReplaceItem(TMP_InputField tmp) {
            if (tmp != null) {
                if (tmp.fontAsset.name == oldFont.name) {
                    tmp.fontAsset = newFont;
                    return true;
                }
            }
            return false;
        }
    }
}
