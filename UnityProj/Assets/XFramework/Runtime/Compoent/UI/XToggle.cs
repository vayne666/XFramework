using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.UI;

namespace XFramework {
    public class XToggle : Toggle {

        public void AddOnValueChange(UnityAction<bool> call) {
            onValueChanged.AddListener(call);
        }

        public void SetOnValueChange(UnityAction<bool> call) {
            onValueChanged.RemoveAllListeners();
            onValueChanged.AddListener(call);
        }
    }
}