using System;

namespace XFramework {

    public abstract class XEventBase {
        protected int length;
        protected Delegate[] handlers;
        public bool IsNullOrEmpty => handlers.Length == 0;
        public int Count => handlers.Length;
        private bool isNeedClean = false;

        public XEventBase() {
            handlers = new Delegate[1];
        }

        public XEventBase(int length) {
            handlers = new Delegate[length];
        }

        public void Add(Delegate handler) {
            if (!CheckAdd(handler)) return;
            if (length + 1 > handlers.Length) {
                Delegate[] listTemp;
                listTemp = new Delegate[handlers.Length * 2];
                Array.Copy(handlers,0,listTemp,0,length);
                handlers = listTemp;
            }

            handlers[length] = handler;
            length++;
        }

        public void Remove(Delegate handler) {
            var c = length;
            for (var i = 0; i < c; i++) {
                if (handlers[i] != handler) continue;
                handlers[i] = null;
                isNeedClean = true;
                break;
            }
        }

        public void RemoveAll() {
            for (var i = 0; i < length; i++) {
                handlers[i] = null;
            }
			isNeedClean = false
            length = 0;
        }

        private bool CheckAdd(Delegate handler) {
            for (int i = 0; i < length; i++) {
                if (handlers[i] != null && handlers[i] == handler) {
                    return false;
                }
            }
            return true;
        }

        public void TryClean() {
            if (!isNeedClean) return;
            isNeedClean = false;
            int write = 0;
			for (int read = 0; read < length; read++){
				var h = handlers[read];
				if (h != null){
				if (write != read)
					handlers[write] = h;
				write++;
				}
			}

			for (int i = write; i < length; i++){
				handlers[i] = null;
			}
			length = write;
        }
    }

    public class XEvent : XEventBase {

        public XEvent() {
        }

        public XEvent(int capacity) : base(capacity) {
        }

        public void Invoke() {
            for (var i = 0; i < length; i++) {
                var item = handlers[i];
                if (item == null) continue;
                var action = item as Action;
                action();
            }
            TryClean();
        }

        public static XEvent operator +(XEvent evn,Action handler) {
            evn.Add(handler);
            return evn;
        }

        public static XEvent operator -(XEvent evn,Action handler) {
            evn.Remove(handler);
            return evn;
        }
    }

    public class XEvent<T> : XEventBase {

        public XEvent() {
        }

        public XEvent(int capacity) : base(capacity) {
        }

        public void Invoke(T arg) {
            for (var i = 0; i < length; i++) {
                var item = handlers[i];
                if (item == null) continue;
                var action = item as Action<T>;
                action(arg);
            }
            TryClean();
        }

        public static XEvent<T> operator +(XEvent<T> evn,Action<T> handler) {
            evn.Add(handler);
            return evn;
        }

        public static XEvent<T> operator -(XEvent<T> evn,Action<T> handler) {
            evn.Remove(handler);
            return evn;
        }
    }

    public class XEvent<T, T1> : XEventBase {

        public XEvent() {
        }

        public XEvent(int capacity) : base(capacity) {
        }

        public void Invoke(T arg,T1 arg1) {
            for (var i = 0; i < length; i++) {
                var item = handlers[i];
                if (item == null) continue;
                var action = item as Action<T,T1>;
                action(arg,arg1);
            }
            TryClean();
        }

        public static XEvent<T,T1> operator +(XEvent<T,T1> evn,Action<T,T1> handler) {
            evn.Add(handler);
            return evn;
        }

        public static XEvent<T,T1> operator -(XEvent<T,T1> evn,Action<T,T1> handler) {
            evn.Remove(handler);
            return evn;
        }
    }

    public class XEvent<T, T1, T2> : XEventBase {

        public XEvent() {
        }

        public XEvent(int capacity) : base(capacity) {
        }

        public void Invoke(T arg,T1 arg1,T2 arg2) {
            for (var i = 0; i < length; i++) {
                var item = handlers[i];
                if (item == null) continue;
                var action = item as Action<T,T1,T2>;
                action(arg,arg1,arg2);
            }
            TryClean();
        }

        public static XEvent<T,T1,T2> operator +(XEvent<T,T1,T2> evn,Action<T,T1,T2> handler) {
            evn.Add(handler);
            return evn;
        }

        public static XEvent<T,T1,T2> operator -(XEvent<T,T1,T2> evn,Action<T,T1,T2> handler) {
            evn.Remove(handler);
            return evn;
        }
    }

    public class XEvent<T, T1, T2, T3> : XEventBase {

        public XEvent() {
        }

        public XEvent(int capacity) : base(capacity) {
        }

        public void Invoke(T arg,T1 arg1,T2 arg2,T3 arg3) {
            for (var i = 0; i < length; i++) {
                var item = handlers[i];
                if (item == null) continue;
                var action = item as Action<T,T1,T2,T3>;
                action(arg,arg1,arg2,arg3);
            }
        }

        public static XEvent<T,T1,T2,T3> operator +(XEvent<T,T1,T2,T3> evn,Action<T,T1,T2,T3> handler) {
            evn.Add(handler);
            return evn;
        }

        public static XEvent<T,T1,T2,T3> operator -(XEvent<T,T1,T2,T3> evn,Action<T,T1,T2,T3> handler) {
            evn.Remove(handler);
            return evn;
        }
    }
}