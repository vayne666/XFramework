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

        public static T GetOrAddComponent<T>(this GameObject go) where T : Component {
            if (go == null) return null;
            var component = go.GetComponent<T>();
            if (component == null) {
                component = go.AddComponent<T>();
            }

            return component;
        }


        public static void ResetTransform(this GameObject go) {
            if (go == null) return;
            go.transform.localScale = Vector3.one;
            go.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
        }

    }
}