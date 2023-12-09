using System;
using System.Collections.Generic;

namespace XFramework {

    [Manager]
    public class XTimer : Manager<XTimer>, IManager, ILog {
        public string Tag => nameof(XTimer);


        private SimpleGuid guid = new();
        private List<Timer> useTimer = new List<Timer>(128);

        public void OnCreate() {
            XEngine.Tick.OnTick += Tick;
        }

        public long Wait(float duration,Action onComplete,int loop = 1,bool isUnscale = false,string group = null) {
            var timer = duration > 0 ? XReferencePool.Get<Timer>() : XReferencePool.Get<FrameTimer>();
            timer.id = guid.Guid;
            timer.duration = MathF.Abs(duration);
            timer.onComplete = onComplete;
            timer.loop = loop;
            timer.group = group;
            timer.isUnscale = isUnscale;
            useTimer.Add(timer);
            return timer.id;
        }

        private void Tick() {
            if (useTimer.Count <= 0) return;
            for (int i = useTimer.Count - 1; i >= 0; i--) {
                var temp = useTimer[i];
                temp.Tick();
                if (temp.IsDone) {
                    useTimer.RemoveAt(i);
                    XReferencePool.Return(temp);
                    i--;
                }
            }
        }

        public void Remove(long id,bool isNeedCompleteCallback = false) {
            foreach (var item in useTimer) {
                if (item.id == id) {
                    item.Remove(isNeedCompleteCallback);
                    return;
                }
            }
        }

        public void RemoveByGroup(string group,bool isNeedCompleteCallback = false) {
            foreach (var item in useTimer) {
                if (!string.IsNullOrEmpty(item.group)) {
                    if (item.group == group) {
                        item.Remove(isNeedCompleteCallback);
                    }
                }
            }
        }
    }
}