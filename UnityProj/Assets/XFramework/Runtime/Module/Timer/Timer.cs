using System;
using UnityEngine;

namespace XFramework {
    public class Timer : IReference {

        public long id;
        public Action onComplete;
        public float duration;
        public string group;
        public int loop;
        public bool isUnscale;

        protected float curTime;
        public bool IsDone { get; private set; }

        public void Tick() {
            if (IsDone) return;
            TickProgress();
            if (curTime > duration) Complete();
        }

        public virtual void TickProgress() {
            curTime += isUnscale ? Time.unscaledDeltaTime : Time.deltaTime;
        }

        public void Remove(bool isNeedCompleteCallbck = false) {
            IsDone = true;
            if (isNeedCompleteCallbck) onComplete?.Invoke();
        }

        private void Complete() {
            onComplete?.Invoke();
            if (loop == -1) {
                curTime = 0;
            } else {
                loop--;
                if (loop > 0) {
                    curTime = 0;
                } else {
                    IsDone = true;
                    onComplete = null;
                }
            }
        }

        public void Release() {
            duration = 0;
            group = string.Empty;
            loop = 0;
            curTime = 0;
            IsDone = false;
        }


    }

    public class FrameTimer : Timer {
        public override void TickProgress() {
            curTime++;
        }
    }
}

