using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XFrame;

namespace XHotfix {
    public class PanelManager {

        public const int LayerSpace = 1000;
        public const int PanelSpace = 50;
        readonly Dictionary<Type,Panel> panels = new();
        readonly Stack<Panel> panelStack = new();
        readonly Dictionary<Type,PanelConfigAttribute> panelConfigs = new();
        IResLoader resLoader;
        public Action OnExit;


        public Transform UIRoot { get { return uiRoot; } }
        private Transform uiRoot;



        public T Open<T>(Action onComplete = null,object param = null) where T : Panel {
            return (T)Open(typeof(T),onComplete,param);
        }


        private Panel Open(Type type,Action onComplete = null,object param = null) {
            if (panels.TryGetValue(type,out Panel panel)) {
                return panel;
            } else {
                panel = GetPanelIns(type);
                panel.OnOpenComplete += onComplete;
            }
            return panel;
        }


        public void Destroy<T>() where T : Panel {
        }

        private void Destroy(Type type) {

        }

        public void Back() {
            if (panelStack.Count > 0) {
                var panel = panelStack.Pop();
                Destroy(panel.GetType());

            } else {
                Exit();
            }

        }
        private void Exit() {
            if (OnExit != null) {
                OnExit.Invoke();
            } else {
                XLog.Warn("Panel Exit");
                Application.Quit();
            }
        }


        private Panel GetPanelIns(Type type) {
            Panel panel = null;
            if (!panelConfigs.TryGetValue(type,out var panelConfig)) {
                //panelConfig = type.GetAttribute<PanelConfigAttribute>();
                panelConfigs[type] = panelConfig;
            }
            panel = (Panel)Activator.CreateInstance(type);
            Debug.Assert(panel != null,$"Create Panel Faild Type:{type.FullName}");
            panel.layer = (int)panelConfig.layer;
            panel.order = GetPanelOrder(panel.layer);
            CreateGameObject(panel,panelConfig,OnAssetLoad);
            panels.Add(type,panel);
            if (panelConfig.isBack) panelStack.Push(panel);
            return panel;
        }


        private void OnAssetLoad(Panel panel,GameObject go) {
            go.transform.parent = uiRoot;
            go.transform.localPosition = Vector3.zero;
            go.transform.localScale = Vector3.one;
            panel.gameObject = go;
            panel.transform = go.transform;
            go.name = panel.GetType().Name;
            CheckCanvas(go,panel.order);
        }

        private void CreateGameObject(Panel panel,PanelConfigAttribute config,Action<Panel,GameObject> onLoadComplete) {
            if (config.isUsePool) {
                UobjectPool.Ins.GetAsync(config.assetPath,(t) => {
                    onLoadComplete?.Invoke(panel,t);
                });
            } else {
                resLoader.LoadAssetAsync<GameObject>(config.assetPath,(t) => {
                    if (t != null) {
                        var go = GameObject.Instantiate(t);
                        onLoadComplete?.Invoke(panel,go);
                    }
                });
            }
        }


        private Panel CreatePanel(Type type) {
            Panel panel = null;
            PanelConfigAttribute config = null;
            var name = type.FullName;
            if (!panelConfigs.TryGetValue(type,out config)) {
                //config = type.GetAttribute<PanelConfigAttribute>();
                panelConfigs[type] = config;
            }
            panel = (Panel)Activator.CreateInstance(type);
            if (panel == null) {
                Debug.LogError("panel null" + type.FullName);
            } else if (config == null) {
                Debug.LogError("config null" + type.FullName);
            }
            if (panel == null || config == null) {
                throw new Exception("open UI faild");
            }

            //UIConfig uiConfig = new UIConfig();
            //uiConfig.assetPath = config.AssetPath;
            //uiConfig.layer = config.UILayer;
            //uiConfig.name = type.FullName;
            //win.UIConfig = uiConfig;
            if (config.isUsePool) {
                UobjectPool.Ins.GetAsync(config.assetPath,(go) => CreatePanel(panel,go));
            } else {
                //   resLoader.LoadAssetAsync()
            }
            //GameObject go = CreateGameObj(config.assetPath);
            //panel.gameObject = go;
            //panel.transform = go.transform;
            //panel.transform.SetParent(LevelRootTransform);
            //go.transform.localPosition = Vector3.zero;
            //go.transform.localScale = Vector3.one;
            //go.name = type.Name;

            //((RectTransform)go.transform).offsetMin = Vector2.zero;
            //((RectTransform)go.transform).offsetMax = Vector2.zero;

            //

            //SetDepth(panel,GetDepthByLayer(config.UILayer));
            //AddToDepthList(name,config);
            //name2Win.Add(name,panel);
            int depth = (int)config.layer * 1000 + 2 * 5;
            return panel;
        }
        private void CreatePanel(Panel panel,GameObject go) {
            //panel.gameObject = go;
            //panel.transform = go.transform;
            //panel.transform.localPosition = Vector3.zero;
            //go.transform.localScale = Vector3.one;
            //go.name = panel.GetType().Name;
            //CheckCanvas(go);
        }


        private void CheckCanvas(GameObject go) {
            //go.GetOrAddComponent<GraphicRaycaster>();
            //var canvas = go.GetOrAddComponent<Canvas>();
            ////canvas.renderMode = RenderMode.ScreenSpaceCamera;
            //canvas.overrideSorting = true;
        }
        private void CheckCanvas(GameObject go,int order) {
            go.GetOrAddComponent<GraphicRaycaster>();
            var canvas = go.GetOrAddComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingOrder = order;
        }


        private int GetPanelOrder(int layer) {
            int order = layer * LayerSpace;
            foreach (var item in panels) {
                if (item.Value.layer == layer) {
                    order += PanelSpace;
                }
            }
            return order;

        }
    }
}
