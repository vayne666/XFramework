using UnityEngine;

namespace XFrame {
    public interface IPoolRule {
        void Get(GameObject go);
        void Return(GameObject go);
    }
}
