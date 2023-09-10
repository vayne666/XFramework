namespace XFramework {

    public class UIUtil {

        public static bool IsSelectedUI() {
            var go = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            return go != null;
        }
    }
}