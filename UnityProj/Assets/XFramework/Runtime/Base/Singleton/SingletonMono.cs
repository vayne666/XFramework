using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFramework {
    public abstract class SingletonMono<T> : MonoBehaviour where T : SingletonMono<T> {
        private static T instance;
        public static T Ins {
            get {
                if (instance == null) {
                    GameObject obj = new(typeof(T).Name);
                    DontDestroyOnLoad(obj);
                    instance = obj.AddComponent<T>();
                }
                return instance;
            }
        }
    }
}
