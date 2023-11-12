using UnityEngine;
using XFramework;

namespace XHotfix {
    internal class Box : Entity {
        Material def;
        Material select;
        Renderer renderer;
        const string MatName = "Mat/Box2.mat";
        public override string GetPrefabName() {
            return "Box1";
        }

        public override void LoadModelComplete() {
            base.LoadModelComplete();
            renderer = transform.GetComponent<Renderer>();
            def = renderer.material;
        }

        public override void Release() {
            base.Release();
            renderer.material = def;
            XEngine.ResLoader.UnLoad(MatName);
        }

        public void EnableSelect(bool enable) {
            if (select == null) {
                select = XEngine.ResLoader.Load<Material>(MatName);
            }
            renderer.material = enable ? select : def;
        }
    }
}
