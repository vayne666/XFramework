using System.Collections;
using UnityEngine;

namespace XFramework {
    public class CoroutineUtil : SingletonMono<CoroutineUtil> {

        public static MonoBehaviour Mono { get { return Ins; } }

        public static Coroutine Run(IEnumerator routine) {
            return Ins.StartCoroutine(routine);
        }

        public static void Stop(Coroutine routine) {
            Ins.StopCoroutine(routine);
        }
    }
}
