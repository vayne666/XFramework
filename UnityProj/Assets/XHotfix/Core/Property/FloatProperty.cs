using System;
using XFramework;
namespace XHotfix {
    public class FloatProperty : IReference {

        private float oldValue;
        private float floatValue;
        public float Value {
            get { return floatValue; }
            set {
                oldValue = floatValue;
                floatValue = value;
                if (oldValue != floatValue)
                    xEvent?.Invoke(oldValue,floatValue);
            }
        }
        XEvent<float,float> xEvent;
        public FloatProperty() {
            floatValue = 0;
        }
        public FloatProperty(int value) {
            this.floatValue = value;
        }

        public void AddListener(Action<float,float> onValueChange,bool invoke = false) {
            if (onValueChange == null) return;
            xEvent ??= new XEvent<float,float>();
            xEvent.Add(onValueChange);
            if (invoke) {
                xEvent?.Invoke(floatValue,floatValue);
            }
        }
        public void RemoveListener(Action<float,float> onValueChange) {
            xEvent?.Remove(onValueChange);
        }
        public void RemoveAllListener() {
            xEvent?.RemoveAll();
        }

        public void Release() {
            RemoveAllListener();
            oldValue = 0;
            floatValue = 0;
        }
    }
}
