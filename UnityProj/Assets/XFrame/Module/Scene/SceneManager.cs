using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace XFrame {
    internal class SceneInfo {
        string sceneName;
        Action<float> onProgress;
        Action onComplete;
        LoadSceneMode LoadSceneMode;
    }

    public class SceneManager : MonoBehaviour {

        public void LoadScene(string name, LoadSceneMode loadSceneMode) {
            if (GameConfig.Instance.isEditorAsset) {

            }
        }

        public void LoadSceneAsync(string name, LoadSceneMode loadSceneMode, Action<float> onProgress, Action onComplete) {

        }
    }
}
