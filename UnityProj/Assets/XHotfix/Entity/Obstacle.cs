using XFramework;
using UnityEngine;
using Codice.CM.Common.Tree;

namespace XHotfix {
    public class Obstacle : Entity {
        public override string GetPrefabName() {
            return "Obstacle3";
        }
    }


    public class Destructive : Entity {

        Material def;
        Material select;
        Renderer renderer;
        const string MatName = "Mat/Green.mat";
        public override string GetPrefabName() {
            return "Destructive1";
        }

        public override void Release() {
            base.Release();
            renderer.material = def;
            XEngine.ResLoader.UnLoad(MatName);
        }

        public override void LoadModelComplete() {
            base.LoadModelComplete();
            renderer = transform.GetComponent<Renderer>();
            def = renderer.material;
        }
        public void ShowOutline() {
            if (select == null) {
                select = XEngine.ResLoader.Load<Material>(MatName);
            }
            renderer.material = select;
        }

        public void HideOutline() {
            renderer.material = def;
        }

    }
}
