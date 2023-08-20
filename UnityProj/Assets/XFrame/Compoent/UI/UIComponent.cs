#if UNITY_EDITOR
using Codice.CM.Common.Tree;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace XFrame {

    public enum UIComponentType {
        Transform,
        GameObject,
        XText,
        XTextTmp,
        XButton,
        XImage,
        XRawImage,
        XToggle,
        XEmpty,
        XList,
        XInputField,
        XInputFieldTmp,

    }

    public class UIComponent : MonoBehaviour {
        public UIComponentType type;
        public bool isBindEvent = true;
    }

  

}
#endif



//static Dictionary<string,string> name2Type = new Dictionary<string,string>() {
//        {"trs","Transform {0};" },
//        {"go","GameObject {0};" },
//        {"txt","XText {0};" },
//        {"img","Image {0};" },
//        {"btn","XButton {0};" },
//        {"tex","RImage {0};" },
//        {"sld","Slider {0};" },
//        {"tog","Toggle {0};" },
//        {"ipt","TMP_InputField {0};" },
//    };