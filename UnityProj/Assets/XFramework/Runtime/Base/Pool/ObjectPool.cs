using System;
using System.Collections.Generic;

namespace XFramework {
    public class ReferencePool {
        private static readonly Dictionary<Type, ObjectPoolItem> Type2ObjPools = new();

        public static T Get<T>() where T : IReference, new() {
            return GetPool(typeof(T)).Get<T>();
        }

        /// <summary>
        /// 创建池子的时候，给定一个容量
        /// </summary>
        /// <param name="capacity"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T Get<T>(int capacity) where T : IReference, new() {
            return GetPool(typeof(T), capacity).Get<T>();
        }

        public static void Return(IReference obj) {
            ObjectPoolItem poolItem = GetPool(obj.GetType());
            poolItem.Release(obj);
        }

        public static void Clear<T>() where T : IReference, new() {
            var type = typeof(T);
            if (!Type2ObjPools.ContainsKey(type)) return;
            Type2ObjPools[type].Claer();
            Type2ObjPools.Remove(type);
        }

        public static void ClearAll() {
            foreach (var item in Type2ObjPools) {
                item.Value.Claer();
            }

            Type2ObjPools.Clear();
        }

        private static ObjectPoolItem GetPool(Type type, int capacity = 0) {
            if (Type2ObjPools.TryGetValue(type, out var pool)) return pool;
            pool = new ObjectPoolItem();
            pool.Init(capacity);
            Type2ObjPools[type] = pool;
            return pool;
        }

        private static bool IsContainsPool(Type type) {
            return Type2ObjPools.ContainsKey(type);
        }
    }

    internal class ObjectPoolItem {
        private Stack<IReference> refPool;

        public int PoolCount => refPool.Count;

        public void Init(int capacity) {
            refPool = capacity > 0 ? new Stack<IReference>(capacity) : new Stack<IReference>();
        }

        public T Get<T>() where T : IReference, new() {
            return refPool.Count > 0 ? (T)refPool.Pop() : new T();
        }

        public void Release(IReference obj) {
            obj.Release();
            refPool.Push(obj);
        }

        public void Claer() {
            refPool.Clear();
        }
    }
}