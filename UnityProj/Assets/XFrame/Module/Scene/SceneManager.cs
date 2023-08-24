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

    [Manager]
    public class SceneManager : Manager<SceneManager>, IManager, ILog {
        public void OnCreate() {

        }
        public string Tag => nameof(SceneManager);

        public void LoadScene(string name,LoadSceneMode loadSceneMode) {
            if (GameConfig.Ins.isEditorAsset) {

            }
        }

        public void LoadSceneAsync(string name,LoadSceneMode loadSceneMode,Action<float> onProgress,Action onComplete) {

        }


    }
}
