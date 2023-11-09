using System;
using XFramework;
namespace XHotfix {
    public class IntProperty : IReference {

        private int oldValue;
        private int intValue;
        public int Value {
            get { return intValue; }
            set {
                oldValue = intValue;
                intValue = value;
                if (oldValue != intValue)
                    xEvent?.Invoke(oldValue,intValue);
            }
        }
        XEvent<int,int> xEvent;
        public IntProperty() {
            intValue = 0;
        }
        public IntProperty(int value) {
            this.intValue = value;
        }

        public void AddListener(Action<int,int> onValueChange,bool invoke = false) {
            if (onValueChange == null) return;
            xEvent ??= new XEvent<int,int>();
            xEvent.Add(onValueChange);
            if (invoke) {
                xEvent?.Invoke(intValue,intValue);
            }
        }
        public void RemoveListener(Action<int,int> onValueChange) {
            xEvent?.Remove(onValueChange);
        }
        public void RemoveAllListener() {
            xEvent?.RemoveAll();
        }

        public void Release() {
            RemoveAllListener();
            oldValue = 0;
            intValue = 0;
        }
    }
}
