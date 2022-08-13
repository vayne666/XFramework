using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace XFrame {
    public class UIRoot : MonoBehaviour {
        public static Camera UICamera;
        public static Canvas RootCanvas;


        [SerializeField] private Camera uiCamera;
        [SerializeField] private Canvas rootCanvas;

        private void Awake() {
            UICamera = uiCamera;
            RootCanvas = rootCanvas;
        }
    }
}