using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace XFramework {

    internal class SceneInfo {
        public string sceneName;
        private Action<float> onProgress;
        public Action onComplete;
        public LoadSceneMode mode;
        private AsyncOperation asyncOperation;

        public void OnAssetComplete() {
        }

        public void Load() {
        }

        public void LoadAsync() {
            var name = Path.GetFileNameWithoutExtension(sceneName);
            asyncOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(name,mode);
        }

        public void Update() {
            if (asyncOperation != null) {
            }
        }
    }

    [Manager]
    public class SceneMgr : Manager<SceneMgr>, IManager, ILog {
        public const string LoadingScene = "Loading";
        private IResLoader resLoader;
        private Dictionary<string,SceneInfo> scenes;

        public void OnCreate() {
            resLoader = XEngine.ResLoader;
        }

        public string Tag => nameof(SceneMgr);

        public void LoadScene(string name,LoadSceneMode mode = LoadSceneMode.Single) {
            string sceneName = GetSceneName(name);
            if (mode == LoadSceneMode.Single) GoToLoading();
#if UNITY_EDITOR
            if (GameConfig.Ins.isEditorAsset) {
                LoadSceneParameters parameters = new() {
                    loadSceneMode = mode,
                    localPhysicsMode = LocalPhysicsMode.None
                };
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(AppConst.ResRootPath + name,parameters);
            } else {
                resLoader.LoadScene(name);
                UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName,mode);
            }
#else
                resLoader.LoadScene(name);
                UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName,mode);
#endif
        }

        public void LoadSceneAsync(string name,Action<float> onProgress,Action onComplete,LoadSceneMode mode,bool isActive = false) {
            if (mode == LoadSceneMode.Single) GoToLoading();
            string sceneName = GetSceneName(name);
            SceneInfo sceneInfo = new();
            sceneInfo.sceneName = name;
            AsyncOperation operation = null;
#if UNITY_EDITOR
            if (GameConfig.Ins.isEditorAsset) {
            } else {
                resLoader.LoadSceneAsync(name,sceneInfo.OnAssetComplete);
            }
            SceneManager.LoadSceneAsync(sceneName);
#else

#endif
        }

        public void UnLoadScene(string name) {
            resLoader.UnLoadScene(name);
            //UnityEngine.SceneManagement.SceneManager.UnloadScene()
        }

        public void SetSceneActive(string name) {
            string sceneName = GetSceneName(name);
            UnityEngine.SceneManagement.Scene scene = SceneManager.GetSceneByName(sceneName);
            SceneManager.SetActiveScene(scene);
        }

        private void GoToLoading() {
            SceneManager.LoadScene(LoadingScene);
        }

        private string GetSceneName(string path) {
            var sceneName = Path.GetFileNameWithoutExtension(path);
            return sceneName;
        }
    }
}