using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFrame {
    public class TimerManager : Singleton<TimerManager>, ILog {
        public string Tag => "TimerManager";
        private static long allocUseId = 0;

        public TimerManager() {
            XEngine.Tick.OnTick += Tick;
        }

        private static long AllocUseId => allocUseId++;
        public List<Timer> useTimer = new List<Timer>(128);


        public long Wait(float duration,Action onComplete,int loop = 1,bool isUnscale = false,string group = null) {
            var timer = duration > 0 ? ObjectPool.Get<Timer>() : ObjectPool.Get<FrameTimer>();
            timer.id = AllocUseId;
            timer.duration = MathF.Abs(duration);
            timer.onComplete = onComplete;
            timer.loop = loop;
            timer.group = group;
            timer.isUnscale = isUnscale;
            useTimer.Add(timer);
            return allocUseId;
        }

        private void Tick() {
            if (useTimer.Count <= 0) return;
            for (int i = useTimer.Count - 1; i >= 0; i--) {
                var temp = useTimer[i];
                temp.Tick();
                if (temp.IsDone) {
                    useTimer.RemoveAt(i);
                    ObjectPool.Return(temp);
                    i--;
                }
            }
        }


        public void RemoveTimerById(long id,bool isNeedCompleteCallback = false) {
            foreach (var item in useTimer) {
                if (item.id == id) {
                    item.Remove(isNeedCompleteCallback);
                }
            }
        }

        public void RemoveTimerByGroup(string group,bool isNeedCompleteCallback = false) {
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
