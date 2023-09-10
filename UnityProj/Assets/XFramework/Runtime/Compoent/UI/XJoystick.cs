using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace XFramework {

    public class Joystick : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler {
        [HideInInspector] public Action onDragStart;
        [HideInInspector] public Action onDragEnd;
        [HideInInspector] public Action<float,float> onDrag;  //update 中执行回调， 如果拖动到边界，停止不动，不会回调OnDrag

        public RectTransform bg;
        public RectTransform center;
        public int radius;

        //private float angle;
        private Vector2 curPos;

        private bool isDrag;

        public void OnDrag(PointerEventData eventData) {
            Vector2 pos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(bg,eventData.position,eventData.pressEventCamera,out pos);
            if (pos.magnitude > radius) {
                pos = pos.normalized * radius;
            }

            center.anchoredPosition = pos;
            curPos = pos.normalized;
            //angle = GetAngle(pos.normalized);
        }

        public void OnBeginDrag(PointerEventData eventData) {
            isDrag = true;
        }

        public void OnEndDrag(PointerEventData eventData) {
            isDrag = false;
            curPos = Vector2.zero;
            center.anchoredPosition = Vector2.zero;
            onDragEnd?.Invoke();
        }

        private void Update() {
            if (isDrag) {
                onDrag?.Invoke(curPos.x,curPos.y);
            }
        }

        private float GetAngle(Vector2 pos) {
            if (pos.x > Vector2.up.x) {
                return Vector3.Angle(Vector2.up,pos);
            } else {
                return 360 - Vector3.Angle(Vector2.up,pos);
            }
        }
    }
}