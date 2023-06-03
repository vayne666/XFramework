using System;
using UnityEngine;

namespace XFrame {
    public class Timer {

        private Action onComplete;
        private float delay;
        private int loop;
        private float curTime;
        private float curFrame;
        private bool isUnscale;
        public bool IsDone { get; private set; }
        public void Tick() {
            if (delay > 0)
                TimeUpdate();
            else
                FrameUpdate();

        }


        private void TimeUpdate() {
            curTime += isUnscale ? Time.unscaledDeltaTime : Time.deltaTime;
            if (curTime >= delay) Complete();
        }
        private void FrameUpdate() {
            curFrame++;
            if (curFrame >= -delay) Complete();
        }

        private void Complete() {
            onComplete?.Invoke();
            if (loop == -1) {
                curTime = 0;
                curFrame = 0;
            } else {
                loop--;
                if (loop > 0) {
                    curTime = 0;
                    curFrame = 0;
                } else {
                    IsDone = true;
                    onComplete = null;
                }
            }
        }
    }
}

