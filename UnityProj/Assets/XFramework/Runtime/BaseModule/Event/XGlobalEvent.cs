using System;
using System.Collections.Generic;

namespace XFramework {

    public class XGlobalEvent : Singleton<XGlobalEvent> {
        private readonly Dictionary<string,XEventBase> events;

        public XGlobalEvent() {
            events = new Dictionary<string,XEventBase>(128);
        }

        #region Subscribe

        public void Subscribe(string name,Action handler,int capacity = 1) {
            if (!events.TryGetValue(name,out XEventBase evn)) {
                evn = new XEvent(capacity);
                events[name] = evn;
            }
            evn.Add(handler);
        }

        public void Subscribe<T>(string name,Action<T> handler,int capacity = 1) {
            if (!events.TryGetValue(name,out XEventBase evn)) {
                evn = new XEvent<T>(capacity);
                events[name] = evn;
            }
            evn.Add(handler);
        }

        public void Subscribe<T, T1>(string name,Action<T,T1> handler,int capacity = 1) {
            if (!events.TryGetValue(name,out XEventBase evn)) {
                evn = new XEvent<T,T1>(capacity);
                events[name] = evn;
            }
            evn.Add(handler);
        }

        public void Subscribe<T, T1, T2>(string name,Action<T,T1,T2> handler,int capacity = 1) {
            if (!events.TryGetValue(name,out XEventBase evn)) {
                evn = new XEvent<T,T1,T2>(capacity);
                events[name] = evn;
            }
            evn.Add(handler);
        }

        public void Subscribe<T, T1, T2, T3>(string name,Action<T,T1,T2,T3> handler,int capacity = 1) {
            if (!events.TryGetValue(name,out XEventBase evn)) {
                evn = new XEvent<T,T1,T2,T3>(capacity);
                events[name] = evn;
            }
            evn.Add(handler);
        }

        #endregion Subscribe

        #region UnSubscribe

        public void UnSubscribe(string name,Action handler) {
            UnSubscribe(name,(Delegate)handler);
        }

        public void UnSubscribe<T>(string name,Action<T> handler) {
            UnSubscribe(name,(Delegate)handler);
        }

        public void UnSubscribe<T, T1>(string name,Action<T,T1> handler) {
            UnSubscribe(name,(Delegate)handler);
        }

        public void UnSubscribe<T, T1, T3>(string name,Action<T,T1,T3> handler) {
            UnSubscribe(name,(Delegate)handler);
        }

        public void UnSubscribe<T, T1, T3, T4>(string name,Action<T,T1,T3,T4> handler) {
            UnSubscribe(name,(Delegate)handler);
        }

        public void UnSubscribeAll(string name) {
            if (events.TryGetValue(name,out XEventBase evn)) {
                evn.RemoveAll();
                events.Remove(name);
            }
        }

        private void UnSubscribe(string name,Delegate cb) {
            if (!events.TryGetValue(name,out XEventBase evn)) {
                return;
            }
            evn.Remove(cb);
            if (evn.IsNullOrEmpty) {
                events.Remove(name);
            }
        }

        #endregion UnSubscribe

        #region Publish

        public void Publish(string name) {
            if (PublisCheck(name,out XEventBase eventBase)) {
                XEvent evn = eventBase as XEvent;
                evn.Invoke();
            }
        }

        public void Publish<T>(string name,T arg) {
            if (PublisCheck(name,out XEventBase eventBase)) {
                XEvent<T> evn = eventBase as XEvent<T>;
                evn.Invoke(arg);
            }
        }

        public void Publish<T, T1>(string name,T arg,T1 arg1) {
            if (PublisCheck(name,out XEventBase eventBase)) {
                XEvent<T,T1> evn = eventBase as XEvent<T,T1>;
                evn.Invoke(arg,arg1);
            }
        }

        public void Publish<T, T1, T2>(string name,T arg,T1 arg1,T2 arg2) {
            if (PublisCheck(name,out XEventBase eventBase)) {
                XEvent<T,T1,T2> evn = eventBase as XEvent<T,T1,T2>;
                evn.Invoke(arg,arg1,arg2);
            }
        }

        public void Publish<T, T1, T2, T3>(string name,T arg,T1 arg1,T2 arg2,T3 arg3) {
            if (PublisCheck(name,out XEventBase eventBase)) {
                XEvent<T,T1,T2,T3> evn = eventBase as XEvent<T,T1,T2,T3>;
                evn.Invoke(arg,arg1,arg2,arg3);
            }
        }

        private bool PublisCheck(string eventName,out XEventBase eventBase) {
            return events.TryGetValue(eventName,out eventBase);
        }

        #endregion Publish
    }
}