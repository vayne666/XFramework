using UnityEngine;

namespace XFramework {

    public static class TransformExt {

        public static T GetOrAddComponent<T>(this Transform transform) where T : Component {
            if (transform != null) {
                var component = transform.GetComponent<T>() ?? transform.gameObject.AddComponent<T>();
                return component;
            }
            return null;
        }

        #region Set Pos

        public static void SetPosX(this Transform transform,float x) {
            var position = transform.position;
            position = new Vector3(x,position.y,position.z);
            transform.position = position;
        }

        public static void SetPosY(this Transform transform,float y) {
            var position = transform.position;
            position = new Vector3(position.x,y,position.z);
            transform.position = position;
        }

        public static void SetPosZ(this Transform transform,float z) {
            var position = transform.position;
            position = new Vector3(position.x,position.y,z);
            transform.position = position;
        }

        public static void SetLocalPosX(this Transform transform,float x) {
            var localPosition = transform.localPosition;
            localPosition = new Vector3(x,localPosition.y,localPosition.z);
            transform.localPosition = localPosition;
        }

        public static void SetLocalPosY(this Transform transform,float y) {
            var localPosition = transform.localPosition;
            localPosition = new Vector3(localPosition.x,y,localPosition.z);
            transform.localPosition = localPosition;
        }

        public static void SetLocalPosZ(this Transform transform,float z) {
            var localPosition = transform.localPosition;
            localPosition = new Vector3(localPosition.x,localPosition.y,z);
            transform.localPosition = localPosition;
        }

        #endregion Set Pos

        public static void SetLayer(this Transform transform,int layer) {
            foreach (var item in transform.GetComponentsInChildren<Transform>()) {
                item.gameObject.layer = layer;
            }
        }

        public static void SetLayer(this Transform transform,string layer) {
            var layerIndex = LayerMask.NameToLayer(layer);
            transform.SetLayer(layerIndex);
        }

        public static void ResetTransform(this Transform transform) {
            if (transform == null) return;
            transform.localScale = Vector3.one;
            transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
        }
    }
}