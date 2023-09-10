using UnityEngine.UI;

namespace XFramework {

    public class XEmpty : MaskableGraphic {

        protected XEmpty() {
            useLegacyMeshGeneration = false;
        }

        protected override void OnPopulateMesh(VertexHelper toFill) {
            toFill.Clear();
        }
    }
}