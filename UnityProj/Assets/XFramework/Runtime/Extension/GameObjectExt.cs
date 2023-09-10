using UnityEngine;

namespace XFramework {

    public static class GameObjectExt {

        public static void DestroySelf(this GameObject go) {
            Object.Destroy(go);
        }

        public static void DestroySelfNow(this GameObject go) {
            Object.DestroyImmediate(go);
        }

        public static void SetDontDestroy(this GameObject go) {
            Object.DontDestroyOnLoad(go);
        }

        public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component {
            if (gameObject == null) return null;
            var component = gameObject.GetComponent<T>();
            if (component == null) {
                component = gameObject.AddComponent<T>();
            }

            return component;
        }
    }
}