using UnityEngine;

namespace XFramework {

    public interface IPoolRule {

        void Get(GameObject go);

        void Return(GameObject go);
    }
}