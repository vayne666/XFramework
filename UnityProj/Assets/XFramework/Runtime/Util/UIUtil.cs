using UnityEngine;

namespace XFramework {

    public class UIUtil {

        public static bool IsSelectedUI => GetSelectedUIObj() != null;

        public static GameObject GetSelectedUIObj() {
            var go = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            return go;
        }
    }
}