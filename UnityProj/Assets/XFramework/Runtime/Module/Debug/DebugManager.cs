using UnityEngine;

namespace XFramework {
    [Manager]
    public class DebugManager : IManager, ILog {
        public int Fps => fps;

        public string Tag => nameof(DebugManager);

        private int fps;
        private float fpsUpdateTime = 0.2f;
        private float curTime = 0;
        private int frame = 0;
        public void OnCreate() {
            XEngine.Tick.OnTick += Tick;

        }
        private void Tick() {
            frame++;
            curTime += Time.deltaTime;
            if (curTime >= fpsUpdateTime) {
                fps = (int)(frame / curTime);
                curTime = 0;
                frame = 0;
            }
        }
    }
}
