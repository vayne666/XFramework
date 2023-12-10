using Sirenix.OdinInspector.Editor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using System.Linq;
using Sirenix.OdinInspector;

namespace XFramework.Editor {

    public class SymbolDefineEditorWindow { // : OdinEditorWindow {

        public const string LOG_DEFINE = "XLOG_DEBUG";

        public List<string> symbols = new List<string>();
        public SymbolDefineEditorWindow() {
            symbols = EditorUtil.GetDefineSymbols();
        }

        [Space(20)]
        [HorizontalGroup("Input")]
        [InlineButton("AddOrRemove")]
        public string symbol = "";

        //[HorizontalGroup("Input")]
        //[Button("AddOrRemove")]
        public void AddOrRemove() {
            if (symbols.Contains(symbol)) {
                symbols.Remove(symbol);
            } else {
                symbols.Add(symbol);
            }
        }


        [ButtonGroup("Button")]
        [Button("EnableLog",30)]
        public void XLog() {
            symbol = LOG_DEFINE;
        }


        [ButtonGroup("Button")]
        [Button("GoogleAds",30)]
        public void EnableGoogleAds() {
            symbol = "GOOGLE_ADS";
        }

        [ButtonGroup("Button")]
        [Button("GoogleAnalytics",30)]
        public void EnableGoogleAnalytics() {
            symbol = "GOOGLE_ANALYTICS";
        }



        [Button("Apply",ButtonSizes.Large), GUIColor(0,1,0)]
        public void Apply() {
            EditorUtil.SetDefineSymbols(symbols.ToArray());
        }
    }
}
