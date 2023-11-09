using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFramework {

    public class UobjectPool {
        private GameObject root;
        private Transform rootTransform;

        Dictionary<string,PoolItem> name2PoolItem = new Dictionary<string,PoolItem>();
        public IPoolRule rule;
        List<PoolItem> items = new List<PoolItem>();

        public UobjectPool(GameObject parent,IPoolRule poolRule) {
            rule = poolRule;
            root = parent;
            rootTransform = root.transform;
        }

        public void Update() {
            var curTime = Time.realtimeSinceStartup;
            for (int i = 0; i < items.Count; i++) {
                var item = items[i];
                if (!item.IsActive) {
                    if (curTime - item.LastCahceTime > UObjectPoolMgr.Ins.InactiveTime) {
                        name2PoolItem.Remove(item.assetName);
                        items.Remove(item);
                        ReferencePool.Return(item);
                        i--;
                    }
                }
            }
        }


        public GameObject Get(string assetName) {
            GameObject go;
            if (!name2PoolItem.TryGetValue(assetName,out var pool)) {
                pool = ReferencePool.Get<PoolItem>();
                pool.assetName = assetName;
                name2PoolItem.Add(assetName,pool);
            }

            go = pool.Get();
            _Get(go);
            return go;
        }

        public void GetAsync(string assetName,Action<GameObject> onComplete) {
            if (!name2PoolItem.TryGetValue(assetName,out var pool)) {
                pool = ReferencePool.Get<PoolItem>();
                pool.assetName = assetName;
            }

            pool.GetAsync((t) => {
                _Get(t);
                onComplete?.Invoke(t);
            });
        }

        public void Cahce(string assetName,GameObject go) {
            if (name2PoolItem.TryGetValue(assetName,out var item)) {
                _Cahce(go);
                item.Cache(go);
            } else {
            }
        }

        public void PreInstantiate(string assetName) {
            GameObject go;
            if (!name2PoolItem.TryGetValue(assetName,out var pool)) {
                pool = ReferencePool.Get<PoolItem>();
                pool.assetName = assetName;
                name2PoolItem.Add(assetName,pool);
            }

            go = pool.PreInstantiate();
            _Cahce(go);
        }


        private void _Get(GameObject go) {
            go.transform.SetParent(null,false);
            rule.Get(go);
        }

        private void _Cahce(GameObject go) {
            go.transform.SetParent(rootTransform,false);
            rule.Return(go);
        }


        public void Clear() {
        }






    }


    public class PoolItem : IReference {
        public string assetName;
        GameObject prefab = null;
        int refCount;

        private Stack<GameObject> objs = new();

        //是否激活， 没有东西在外面就没有激活
        public bool IsActive => refCount == 0;

        //最后一次归还时间， 长时间不用可以销毁了
        public float LastCahceTime;

        public GameObject Get() {
            refCount++;
            if (objs.Count > 0) {
                return objs.Pop();
            } else {
                if (prefab == null) {
                    prefab = UObjectPoolMgr.ResLoader.Load<GameObject>(assetName);
                }

                return CreateGameObj();
            }
        }

        public void GetAsync(Action<GameObject> comolete) {
            if (objs.Count > 0) {
                comolete?.Invoke(objs.Pop());
            } else {
                UObjectPoolMgr.ResLoader.LoadAsync<GameObject>(assetName,(t) => {
                    prefab = t;
                    comolete?.Invoke(CreateGameObj());
                });
            }
        }

        public void Cache(GameObject go) {
            objs.Push(go);
            refCount--;
            if (refCount == 0) {
                LastCahceTime = Time.realtimeSinceStartup;
            }
        }

        public GameObject PreInstantiate() {
            if (prefab == null) {
                prefab = UObjectPoolMgr.ResLoader.Load<GameObject>(assetName);
            }

            GameObject go = CreateGameObj();
            objs.Push(go);
            return go;
        }


        private GameObject CreateGameObj() {
            return GameObject.Instantiate(prefab);
        }

        private void InternalClear() {
            prefab = null;
            refCount = 0;
            LastCahceTime = 0;
            while (objs.Count > 0) {
                var obj = objs.Pop();
                GameObject.Destroy(obj);
            }

            UObjectPoolMgr.ResLoader.UnLoad(assetName);
            assetName = null;
        }

        public void Release() {
            InternalClear();
        }
    }
}
