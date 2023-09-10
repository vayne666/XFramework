using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFramework {
    public class Tick {
        public XEvent OnTick { get; set; }

        public XEvent OnTick5 { get; set; }

        public XEvent OnTick10 { get; set; }

        public XEvent OnFixedTick { get; set; }

        private int tickCount;
        public Tick() {
            OnTick = new XEvent(16);
            OnTick5 = new XEvent();
            OnTick10 = new XEvent();
            OnFixedTick = new XEvent();
        }
        public void Update() {
            tickCount++;
            OnTick.Invoke();
            if (tickCount % 5 == 0) {
                OnTick5.Invoke();
            }
            if (tickCount % 10 == 0) {
                OnTick10.Invoke();
                tickCount = 0;
            }
        }

        public void FixedUpdate() {
            OnFixedTick.Invoke();
        }
    }
}
