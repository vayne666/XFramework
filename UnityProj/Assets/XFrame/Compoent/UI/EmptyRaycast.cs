using UnityEngine.UI;

namespace XFrame {
    public class EmptyRaycast : MaskableGraphic {
        protected EmptyRaycast() { useLegacyMeshGeneration = false; }

        protected override void OnPopulateMesh(VertexHelper toFill) { toFill.Clear(); }
    }
}