using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFramework {

    [Manager]
    public class UobjectPool : Manager<UobjectPool>, IManager, ILog {
        public string Tag => nameof(UobjectPool);

        public IPoolRule SetActiveRule { get; private set; }
        public IPoolRule SetLayerRule { get; private set; }
        public IPoolRule MovePosRule { get; private set; }

        #region Setting

        /// <summary>
        /// 不活跃被清理的时间
        /// </summary>
        public float InactiveTime { get; set; } = 120;

        /// <summary>
        /// 是否回收不活跃的池子
        /// </summary>
        public bool IsReleaseInactivePool = false;

        public int PoolMaxCount { get; set; } = 200;

        public int FrameInstanceCount { get; set; } = 8;

        #endregion Setting

        private IResLoader resLoader;
        private Dictionary<string,PoolItem> pools;

        public void OnCreate() {
            SetActiveRule = new SetActiveRule();
            SetLayerRule = new SetLayerRule();
            MovePosRule = new MovePosPoolRule();
        }

        public GameObject Get(string name,IPoolRule rule = null) {
            IPoolRule poolRule = rule ?? SetActiveRule;
            if (!pools.TryGetValue(name,out var pool)) {
            }
            var go = pool.Get();
            rule.Get(go);
            return null;
        }

        public void GetAsync(string name,Action<GameObject> onComplete) {
        }

        public void GetAsync(string name,Transform parent,Action<GameObject> onComplete) {
        }

        public void Return(GameObject obj) {
        }

        private void CreatePool() {
        }

        public void Tick() {
        }

        public void Test() {
            Get("",SetActiveRule);
        }
    }

    internal class PoolItem : IReference {
        public string name;
        private GameObject prefab;
        public int RefCount { get; private set; }
        public bool IsActive => RefCount == 0;
        private Stack<GameObject> objs = new Stack<GameObject>();
        public float LastCahceTime;
        private int resLoadNum;

        public GameObject Get() {
            if (objs.Count > 0) {
                RefCount++;
                return objs.Pop();
            } else {
                if (prefab == null) {
                    prefab = XEngine.ResLoader.Load<GameObject>(name);
                }
                var go = CreateGameObject();
                if (go != null) {
                    RefCount++;
                    return go;
                }
            }
            return null;
        }

        public GameObject GetAsync(Action<GameObject> onComplete) {
            if (objs.Count > 0) {
                RefCount++;
                onComplete?.Invoke(objs.Pop());
            } else {
                if (prefab != null) {
                    RefCount++;
                    onComplete?.Invoke(CreateGameObject());
                } else {
                    XEngine.ResLoader.LoadAsync<GameObject>(name,(go) => {
                        if (go != null) {
                            resLoadNum++;
                            prefab = go;
                            RefCount++;
                            onComplete?.Invoke(CreateGameObject());
                        }
                    });
                }
            }
            return null;
        }

        public void Return(GameObject go) {
            objs.Push(go);
            RefCount--;
            if (RefCount == 0) LastCahceTime = Time.realtimeSinceStartup;
        }

        public void Release() {
        }

        private GameObject CreateGameObject() {
            if (prefab == null) return null;
            return GameObject.Instantiate(prefab);
        }

        private void OnAssetLoadComplete() {
        }
    }
}