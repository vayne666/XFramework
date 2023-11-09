using System;
using XFramework;
namespace XHotfix {
    public class ObjectProperty : IReference {

        private object oldValue;
        private object objValue;
        public object Value {
            get { return objValue; }
            set {
                oldValue = objValue;
                objValue = value;
                if (oldValue == null || objValue == null || oldValue != objValue)
                    xEvent?.Invoke(oldValue,objValue);
            }
        }
        XEvent<object,object> xEvent;
        public ObjectProperty() {
            objValue = null;
        }
        public ObjectProperty(int value) {
            this.objValue = value;
        }

        public void AddListener(Action<object,object> onValueChange,bool invoke = false) {
            if (onValueChange == null) return;
            xEvent ??= new XEvent<object,object>();
            xEvent.Add(onValueChange);
            if (invoke) {
                xEvent?.Invoke(objValue,objValue);
            }
        }
        public void RemoveListener(Action<object,object> onValueChange) {
            xEvent?.Remove(onValueChange);
        }
        public void RemoveAllListener() {
            xEvent?.RemoveAll();
        }

        public void Release() {
            RemoveAllListener();
            oldValue = null;
            objValue = null;
        }
    }
}
