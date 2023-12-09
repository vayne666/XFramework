using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using XFramework;

namespace XHotfix {
    public class PanelManager : Singleton<PanelManager> {
        public const int LayerSpace = 1000;
        public const int PanelSpace = 50;
        readonly Dictionary<Type,Panel> panels = new();
        readonly Dictionary<Type,PanelConfigAttribute> panelConfigs = new();
        readonly List<Panel> returnPanels = new();
        IResLoader resLoader;
        public Action OnExit;
        private Transform uiRoot;

        public PanelManager() {
            uiRoot = UIRoot.RootCanvas.transform;
            resLoader = XEngine.ResLoader;
        }

        public T Open<T>(Action onComplete = null,object param = null) where T : Panel {
            return (T)Open(typeof(T),onComplete,param);
        }

        public T GetPanel<T>() where T : Panel {
            var t = typeof(T);
            panels.TryGetValue(t,out var panel);
            return (T)panel;
        }

        public void Hide<T>() {
            var t = typeof(T);
            if (panels.TryGetValue(t,out var panel)) {
                if (panel.state == PanelState.Open) {
                    panel.OnHide();
                }
            }
        }

        public void Destroy<T>() where T : Panel {
            var t = typeof(T);
            Destroy(t);
        }

        public void Back() {
            if (returnPanels.Count > 0) {
                var panel = returnPanels[0];
                if (panel.state >= PanelState.Loaded) {
                    Destroy(panel.GetType());
                }
            } else {
                Exit();
            }

        }
        public void Destroy(Type type) {
            if (panels.TryGetValue(type,out var panel)) {
                if (panel.state >= PanelState.Loaded) {
                    panel.OnDestroy();
                    var cfg = panelConfigs[type];
                    if (cfg.isUsePool) {
                        XObjectPool.Ins.Cahce(panel.gameObject);
                    } else {
                        GameObject.Destroy(panel.gameObject);
                        resLoader.UnLoad(cfg.assetPath);
                    }
                    panels.Remove(type);
                    returnPanels.Remove(panel);
                }
            }
        }


        private Panel Open(Type type,Action onComplete = null,object param = null) {
            if (panels.TryGetValue(type,out Panel panel)) {
                if (panel.state >= PanelState.Loaded) {
                    panel.OnOpen(param);
                } else {
                    panel.OnOpenComplete += onComplete;
                }
                return panel;
            } else {
                panel = CreatePanel(type);
                panel.openParam = param;
                panel.OnOpenComplete += onComplete;
            }
            return panel;
        }

        private Panel CreatePanel(Type type) {
            Panel panel = null;
            PanelConfigAttribute config = null;
            var name = type.FullName;
            if (!panelConfigs.TryGetValue(type,out config)) {
                config = type.GetCustomAttribute<PanelConfigAttribute>();
                if (config != null) {
                    panelConfigs[type] = config;
                }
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
            var layer = (int)config.layer;
            //var order = GetPanelOrder(layer);
            //panel.order = order;
            panel.state = PanelState.Loading;
            panel.layer = layer;
            if (config.isUsePool) {
                XObjectPool.Ins.GetAsync(config.assetPath,(go) => CreatePanel(panel,go));
            } else {
                resLoader.LoadAsync<GameObject>(config.assetPath,(t) => {
                    CreatePanel(panel,GameObject.Instantiate(t));
                });
            }
            panels[type] = panel;
            if (config.isBack) {
                returnPanels.Add(panel);
            }
            return panel;
        }
        private void CreatePanel(Panel panel,GameObject go) {
            go.transform.SetParent(uiRoot,false);
            //go.transform.parent = uiRoot;
            panel.gameObject = go;
            panel.transform = go.transform;
            panel.transform.localPosition = Vector3.zero;
            go.transform.localScale = Vector3.one;
            var rectTrs = go.GetComponent<RectTransform>();
            rectTrs.anchorMin = Vector2.zero;
            rectTrs.anchorMax = Vector2.one;
            rectTrs.offsetMin = Vector2.zero;
            rectTrs.offsetMax = Vector2.zero;
            go.name = panel.GetType().Name;
            var canvas = CheckCanvas(go);
            panel.canvas = canvas;
            RefreshDepth(panel.layer);
            panel.OnInit();
            panel.OnOpen(panel.openParam);
        }


        private Canvas CheckCanvas(GameObject go) {
            go.GetOrAddComponent<GraphicRaycaster>();
            var canvas = go.GetOrAddComponent<Canvas>();
            canvas.overrideSorting = true;
            //canvas.sortingOrder = order;
            return canvas;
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

        private void RefreshDepth(int layer) {
            int order = layer * LayerSpace;
            foreach (var item in panels) {
                if (item.Value.layer == layer) {
                    order += PanelSpace;
                    item.Value.Order = order;
                }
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
    }
}
