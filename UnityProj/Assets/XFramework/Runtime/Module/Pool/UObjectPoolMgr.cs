using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFramework {


    public class UObjectInfo : IReference {
        public string AssetName;
        public string PoolName;
        public UobjectPool Pool;

        public void Cahce(GameObject go) {
            Pool.Cahce(AssetName,go);
        }

        public void Release() {
            AssetName = null;
            PoolName = null;
            Pool = null;
        }
    }

    public enum PoolType {
        SetActive,
        MovePos,
        SetLayer,
    }


    [Manager]
    public class UObjectPoolMgr : Manager<UObjectPoolMgr>, IManager, ILog {
        public string Tag => nameof(UObjectPoolMgr);

        public const string DefPoolName = "defpool";
        Dictionary<int,UObjectInfo> id2Pool = new();
        Dictionary<PoolType,UobjectPool> allPool = new();
        UobjectPool defpool;
        List<UobjectPool> pools = new(); //用来遍历的池子

        private PreInstantiate preInstantiate;

        public static IResLoader ResLoader;


        /// <summary>
        /// 不活跃被清理的时间
        /// </summary>
        public float InactiveTime = 300;
        /// <summary>
        /// 是否回收不活跃的池子
        /// </summary>
        public bool IsReleaseInactivePool = true;
        public int PoolMaxCount = 200;
        public int FrameInstanceCount = 8;

        GameObject root;


        public void OnCreate() {
            ResLoader = XEngine.ResLoader;
            root = new GameObject("UObjectPool");
            root.SetDontDestroy();
            preInstantiate = new PreInstantiate(FrameInstanceCount,PreInstantiateCreate);
            CreatePool(PoolType.SetActive,new SetActiveRule());
            CreatePool(PoolType.MovePos,new MovePosPoolRule());
            CreatePool(PoolType.SetLayer,new SetLayerRule());
            XEngine.Tick.OnTick += Tick;
        }

        public void Tick() {
            preInstantiate?.Update();
            if (IsReleaseInactivePool) {
                foreach (var item in pools) {
                    item.Update();
                }
            }
        }

        public GameObject Get(string name,PoolType poolType = PoolType.SetActive) {
            if (string.IsNullOrEmpty(name)) return null;
            UobjectPool pool = GetPool(poolType);
            GameObject go = pool.Get(name);
            AddId2Pool(name,go,pool);
            return go;
        }

        public void GetAsync(string name,Action<GameObject> onComplete,PoolType poolType = PoolType.SetActive) {
            UobjectPool pool = GetPool(poolType);
            pool.GetAsync(name,(go) => {
                AddId2Pool(name,go,pool);
                onComplete?.Invoke(go);
            });
        }

        public void Cahce(GameObject go) {
            var id = go.GetInstanceID();
            if (id2Pool.TryGetValue(id,out var info)) {
                info.Cahce(go);
                ReferencePool.Return(info);
                id2Pool.Remove(id);
            } else {
                this.Error($"not from here gameobject:{go.name}");
            }
        }

        public void ClearPool(PoolType poolType) {
            if (allPool.TryGetValue(poolType,out var pool)) {
                pool.Clear();
            }
        }



        private UobjectPool CreatePool(PoolType poolType,IPoolRule rule) {
            if (!allPool.TryGetValue(poolType,out var pool)) {
                pool = new UobjectPool(root,rule);
                allPool.Add(poolType,pool);
                pools.Add(pool);
            }
            return pool;
        }

        public void PreInstace(List<PreInstantiateInfo> preInstanceInfos,Action<float> onProgerss,Action onComplete,string poolName = DefPoolName) {
            if (preInstanceInfos.Count < 1) {
                return;
            }

            preInstantiate.OnProgress = onProgerss;
            preInstantiate.OnComplete = onComplete;
            preInstantiate.Start(preInstanceInfos);
        }

        private UobjectPool GetPool(PoolType poolType) {
            if (!allPool.TryGetValue(poolType,out var pool)) {
                this.Error($"需要先注册pool:{poolType}");
            }

            return pool;
        }

        private void AddId2Pool(string assetName,GameObject go,UobjectPool pool) {
            var idx = go.GetInstanceID();
            var info = ReferencePool.Get<UObjectInfo>();
            info.AssetName = assetName;
            info.Pool = pool;
            id2Pool.Add(idx,info);
        }

        private void PreInstantiateCreate(string assetName,PoolType poolType = PoolType.SetActive) {
            UobjectPool pool = GetPool(poolType);
            pool.PreInstantiate(assetName);
        }


    }


}