using System;
using System.Collections.Generic;

namespace XFramework {

    public class PreInstantiateInfo {
        public string AssetName;
        public int Count;
        public PoolType PoolType;
    }
    public class PreInstantiate {

        private int frameCount = 8;
        private List<PreInstantiateInfo> datas;


        private int totalCount;
        private int currentCount;

        private int currentLoadCount;


        public Action<string,PoolType> OnCreate;
        public Action<float> OnProgress;
        public Action OnComplete;

        public bool IsDone;

        public PreInstantiate(int frameCount,Action<string,PoolType> onCreate) {
            this.frameCount = frameCount;
            OnCreate = onCreate;
            IsDone = true;
        }

        public bool Start(List<PreInstantiateInfo> infos) {
            if (IsDone) {
                datas = infos;
                foreach (var item in infos) {
                    totalCount += item.Count;
                }

                //totalCount = datas.Count;
                currentCount = 0;
                IsDone = false;
                return true;
            }

            return false;
        }

        public void Update() {
            if (IsDone) return;
            for (int i = 0; i < datas.Count; i++) {
                var item = datas[i];
                if (string.IsNullOrEmpty(item.AssetName) || item.Count <= 0) {
                    LoadSingleComplete();
                    datas.Remove(item);
                    i--;
                }

                int count = item.Count;
                var surplusCount = frameCount - currentLoadCount;
                if (count <= surplusCount) {
                    currentLoadCount += count;
                    Create(item,count);
                    var surplus = frameCount - currentLoadCount;
                    datas.Remove(item);
                    //LoadSingleComplete();
                    i--;

                    if (surplus == 0) {
                        currentLoadCount = 0;
                        return;
                    }
                } else {
                    Create(item,surplusCount);
                    item.Count = count - surplusCount;
                    currentLoadCount = 0;
                    return;
                }
            }
        }

        public void Create(PreInstantiateInfo info,int count) {
            //Debug.LogError($"create=> {info.AssetName}  count={count}  frameCount={Time.frameCount}");
            for (int i = 0; i < count; i++) {
                OnCreate?.Invoke(info.AssetName,info.PoolType);
            }

            currentCount += count;
            OnProgress?.Invoke((float)currentCount / totalCount);
            if (currentCount == totalCount) {
                LoadAllComplete();
            }
        }


        public void LoadSingleComplete() {
            currentCount++;
            float progress = (float)currentCount / totalCount;
            //XLog.Info("progress ==> " + progress);
            OnProgress?.Invoke(progress);
            if (progress >= 1) {
                LoadAllComplete();
                // Debug.LogError("complete ==> ");
                // OnComplete?.Invoke();
            }
        }

        public void LoadAllComplete() {
            OnComplete?.Invoke();
            IsDone = true;
            currentLoadCount = 0;
            totalCount = 0;
            currentCount = 0;
            OnProgress = null;
            OnComplete = null;
        }
    }
}

