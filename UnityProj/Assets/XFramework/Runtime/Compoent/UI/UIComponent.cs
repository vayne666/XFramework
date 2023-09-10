#if UNITY_EDITOR
using Codice.CM.Common.Tree;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace XFramework {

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


        public void CheckType() {

            if (this.GetComponent<XText>() != null) {
                type = UIComponentType.XText;
            } else if (GetComponent<XTextTmp>() != null) {
                type = UIComponentType.XTextTmp;
            } else if (GetComponent<XButton>() != null) {
                type = UIComponentType.XButton;
            } else if (GetComponent<XImage>() != null) {
                type = UIComponentType.XImage;
            } else if (GetComponent<XRawImage>() != null) {
                type = UIComponentType.XRawImage;
            } else if (GetComponent<XToggle>() != null) {
                type = UIComponentType.XToggle;
            } else if (GetComponent<XEmpty>() != null) {
                type = UIComponentType.XEmpty;
            } else if (GetComponent<XList>() != null) {
                type = UIComponentType.XList;
            } else if (GetComponent<XInputField>() != null) {
                type = UIComponentType.XInputField;
            } else if (GetComponent<XInputFieldTmp>() != null) {
                type = UIComponentType.XInputFieldTmp;
            } else if (gameObject.name.StartsWith("trs")) {
                type = UIComponentType.Transform;
            } else {
                type = UIComponentType.GameObject;
            }

        }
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