using System;

namespace XFrame {
    public abstract class XEventBase {
        protected int length;
        protected Delegate[] callbacks;
        public bool IsNullOrEmpty => callbacks.Length == 0;
        public int Count => callbacks.Length;

        public XEventBase() {
            callbacks = new Delegate[1];
        }

        public void Init(int capacity = 1) {
            callbacks = new Delegate[capacity];
        }

        protected void Subscribe(Delegate callBack) {
            if (length + 1 > callbacks.Length) {
                Delegate[] listTemp;
                listTemp = new Delegate[callbacks.Length * 2];
                Array.Copy(callbacks, 0, listTemp, 0, length);
                callbacks = listTemp;
            }

            callbacks[length] = callBack;
            length++;
        }

        protected void UnSubscribe(Delegate callBack) {
            var c = length;
            for (var i = 0; i < c; i++) {
                if (callbacks[i] != callBack) continue;
                callbacks[i] = null;
                TryClean();
                break;
            }
        }

        public void UnSubscribeAll() {
            for (var i = 0; i < length; i++) {
                callbacks[i] = null;
            }

            length = 0;
        }

        private bool CheckAdd(Delegate callBack) {
            for (int i = 0; i < length; i++) {
                if (callbacks[i] == callBack) {
                    return false;
                }
            }

            return true;
        }

        private void TryClean() {
            var i = length;
            while (i > 0) {
                i--;
                if (callbacks[i] != null) continue;
                length--;
                for (var j = i; j < length; j++) {
                    callbacks[i] = callbacks[i + 1];
                }
            }
        }
    }

    public class XEvent : XEventBase {
        public void Invoke() {
            for (var i = 0; i < length; i++) {
                var item = callbacks[i];
                if (item == null) continue;
                var action = item as Action;
                action?.Invoke();
            }
        }

        public static XEvent operator +(XEvent evn, Action cb) {
            evn.Subscribe(cb);
            return evn;
        }

        public static XEvent operator -(XEvent evn, Action cb) {
            evn.UnSubscribe(cb);
            return evn;
        }
    }

    public class XEvent<T> : XEventBase {
        public void Invoke(T arg) {
            for (var i = 0; i < length; i++) {
                var item = callbacks[i];
                if (item == null) continue;
                var action = item as Action<T>;
                action?.Invoke(arg);
            }
        }

        public static XEvent<T> operator +(XEvent<T> evn, Action<T> cb) {
            evn.Subscribe(cb);
            return evn;
        }

        public static XEvent<T> operator -(XEvent<T> evn, Action<T> cb) {
            evn.UnSubscribe(cb);
            return evn;
        }
    }

    public class XEvent<T, T1> : XEventBase {
        public void Invoke(T arg, T1 arg1) {
            for (var i = 0; i < length; i++) {
                var item = callbacks[i];
                if (item == null) continue;
                var action = item as Action<T, T1>;
                action?.Invoke(arg, arg1);
            }
        }

        public static XEvent<T, T1> operator +(XEvent<T, T1> evn, Action<T, T1> cb) {
            evn.Subscribe(cb);
            return evn;
        }

        public static XEvent<T, T1> operator -(XEvent<T, T1> evn, Action<T, T1> cb) {
            evn.UnSubscribe(cb);
            return evn;
        }
    }

    public class XEvent<T, T1, T2> : XEventBase {
        public void Invoke(T arg, T1 arg1, T2 arg2) {
            for (var i = 0; i < length; i++) {
                var item = callbacks[i];
                if (item == null) continue;
                var action = item as Action<T, T1, T2>;
                action?.Invoke(arg, arg1, arg2);
            }
        }

        public static XEvent<T, T1, T2> operator +(XEvent<T, T1, T2> evn, Action<T, T1, T2> cb) {
            evn.Subscribe(cb);
            return evn;
        }

        public static XEvent<T, T1, T2> operator -(XEvent<T, T1, T2> evn, Action<T, T1, T2> cb) {
            evn.UnSubscribe(cb);
            return evn;
        }
    }

    public class XEvent<T, T1, T2, T3> : XEventBase {
        public void Invoke(T arg, T1 arg1, T2 arg2, T3 arg3) {
            for (var i = 0; i < length; i++) {
                var item = callbacks[i];
                if (item == null) continue;
                var action = item as Action<T, T1, T2, T3>;
                action?.Invoke(arg, arg1, arg2, arg3);
            }
        }


        public static XEvent<T, T1, T2, T3> operator +(XEvent<T, T1, T2, T3> evn, Action<T, T1, T2, T3> cb) {
            evn.Subscribe(cb);
            return evn;
        }

        public static XEvent<T, T1, T2, T3> operator -(XEvent<T, T1, T2, T3> evn, Action<T, T1, T2, T3> cb) {
            evn.UnSubscribe(cb);
            return evn;
        }
    }
}