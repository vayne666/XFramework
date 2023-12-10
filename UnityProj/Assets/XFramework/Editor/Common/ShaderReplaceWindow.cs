using Sirenix.OdinInspector;
using UnityEngine;

namespace XFramework.Editor {
    public class ShaderReplaceWindow {
        public Shader oldShader;
        public Shader newShader;


        [Button("ReplaceSeleted",ButtonSizes.Large)]
        public void ReplaceSeleted() {

        }

        [Button("ReplaceAll",ButtonSizes.Large)]
        public void ReplaceAll() {

        }

        private bool ReplaceItem(Material mat) {
            if (mat == null) return false;
            if (mat.shader.name == oldShader.name) {
                mat.shader = newShader;
                return true;
            }
            return false;
        }
    }
}
