using System.Collections.Generic;
using UnityEngine;
using X3rd;
using XFramework;
namespace XHotfix {


    public static class GameEvent {
        public const string CompletedNumChange = "CompletedNumChange";  //完成目标点变化
        public const string CompletedLevel = "CompletedLevel";  //完成关卡

        public const string RemoveItemChange = "RemoveItemChange";  //道具变更
        public const string RevokeItemChange = "RevokeItemChange";  //道具变更
    }


    public class GameManager : Singleton<GameManager> {

        public const string CompletedNumChange = "CompletedNumChange";  //完成目标点变化
        public const string CompletedLevel = "CompletedLevel";  //完成关卡

        private Map map;
        public Map Map { get { return map; } }

        readonly Stack<Modify> modifys = new();
        readonly SafeDictionary<int,Entity> entitys = new();
        readonly SimpleGuid simpleGuid = new();
        readonly List<GameObject> mapObjs = new();
        public Player player;

        MainCamera mainCamera;
        PlayerInput playerInput;
        public GameManager Init() {
            GameData.Ins.Init();
            mainCamera = new MainCamera();
            playerInput = new PlayerInput();
            XEngine.Tick.OnTick += Tick;
            return this;
        }

        public void StartGameNext() {
            var level = GameData.Ins.NextLevel;
            if (level <= GameData.Ins.MaxLevel) {
                StartGameLevel(level);
            } else {
                Debug.Log("没有下一个关卡了");
            }

        }
        public void StartGameCurrent() {
            var level = GameData.Ins.Level;
            ThirdManager.Ins.Analytics.LevelStart(level.ToString());
            StartGameLevel(level);
        }

        public void StartGameLevel(int level) {
            LoadMap(level);
        }

        public void ResetGame() {
            if (GameData.Ins.InMatchData.step.Value == 0) return;
            var level = GameData.Ins.InMatchData.level;
            StartGameLevel(level.Value);
        }

        public Entity GetEntity(int id) {
            return entitys[id];
        }

        public Entity GetEntity(Vector2Int pos) {
            foreach (var item in entitys.Values) {
                if (item.GridPos == pos) return item;
            }
            return null;
        }

        public void RemoveEntity(int id) {
            var entity = entitys[id];
            if (entity != null) {
                entity.Release();
                entitys.Remove(id);
                GameData.Ins.RemoveItem--;
            }
        }


        public bool Move(Entity entity,Vector2Int moveDir) {
            Vector2Int pos = entity.GridPos;
            pos += moveDir;
            var next = map.GetGrid(pos);
            if (next == null) return false;
            var nextEntity = GetEntity(pos);
            if (nextEntity != null && nextEntity.IsObstacle) return false;
            Modify modify = new Modify();
            if (nextEntity == null) {
                // 空地
            } else {
                //箱子
                var afterPos = pos + moveDir;
                var afterGrid = map.GetGrid(afterPos);
                if (afterGrid == null) return false;    //已经到边界了，箱子推不动
                var afterEntity = GetEntity(afterPos);
                if (afterEntity != null) return false;  //箱子前面还有东西
                modify.Add(ModifyItem.Create(nextEntity));
                SetEntityPos(nextEntity,afterPos);
            }
            modify.Add(ModifyItem.Create(entity));
            SetEntityPos(entity,pos);
            modifys.Push(modify);
            GameData.Ins.InMatchData.step.Value++;
            CheckTargetPoint();
            return true;
        }



        private void LoadMap(int level) {
            Clear();
            GameData.Ins.InMatchData.level.Value = level;
            simpleGuid.Reset();
            var mapText = XEngine.ResLoader.Load<TextAsset>($"Map/map{level}.bytes");
            if (mapText != null) {
                SceneMgr.Ins.LoadScene("Scene/mapEmpty.unity");
                map = XJsonUtil.ToObject<Map>(mapText.text);
                TimerMgr.Ins.Wait(-2,() => {
                    map.Foreach(CreateEntity);
                    if (player != null) {
                        mainCamera.BindTarget(player.transform);
                    }
                    CheckTargetPoint();

                });

            }

        }
        public void Back() {
            if (modifys.Count == 0) return;
            var modify = modifys.Pop();
            foreach (var item in modify.items) {
                var entity = GetEntity(item.id);
                SetEntityPos(entity,item.gridPos);
            }
            CheckTargetPoint();
            GameData.Ins.InMatchData.step.Value++;
            GameData.Ins.RevokeItem--;
        }


        private void CreateEntity(Grid grid,Vector2Int pos) {
            Entity entity = null;
            if (grid.IsPlayer) {
                entity = new Player();
                player = entity as Player;
                entity.entityType = EntityType.Player;
            } else if (grid.IsBox) {
                entity = new Box();
                entity.entityType = EntityType.Box;
            } else if (grid.IsObstacle) {
                entity = new Obstacle();
                entity.entityType = EntityType.Obstacle;
            } else if (grid.IsDestructive) {
                entity = new Destructive();
                entity.entityType = EntityType.Destructive;
            }

            CreateGround(pos);

            if (grid.IsTargetPoint) {
                CreateTargetPoint(pos);
                GameData.Ins.InMatchData.totalPoint.Value++;
            }


            if (entity != null) {
                entity.Id = (int)simpleGuid.Guid;
                entity.GridPos = pos;
                entity.LoadModel();
                entitys.Add(entity.Id,entity);
                SetEntityPos(entity,entity.GridPos);
            }
        }




        private void CreateTargetPoint(Vector2Int pos) {
            var go = UObjectPoolMgr.Ins.Get($"Prefab/{GameData.Ins.TargetPoint}.prefab");
            if (go != null) {
                SetGameobjectPos(go,pos);
                mapObjs.Add(go);
            }
        }

        private void CreateGround(Vector2Int pos) {
            var go = UObjectPoolMgr.Ins.Get($"Prefab/Ground2.prefab");
            if (go != null) {
                SetGameobjectPos(go,pos);
                mapObjs.Add(go);
            }
        }


        private void SetEntityPos(Entity entity,Vector2Int pos) {
            entity.GridPos = pos;
            entity.Position = GetWorldPosByGrid(pos);
            if (entity.IsObstacle || entity.IsDestructive) {
                entity.Position = new Vector3(entity.Position.x,entity.Position.y + 0.6f,entity.Position.z);
            }
        }
        private void SetGameobjectPos(GameObject obj,Vector2Int pos) {
            obj.transform.position = GetWorldPosByGrid(pos);
        }

        private Vector3 GetWorldPosByGrid(Vector2Int gridPos) {
            Vector3 res = Vector3.zero;
            res.x = (gridPos.x) * map.gridSize.x + map.originPoint.x;
            res.y = map.originPoint.y;
            res.z = (gridPos.y) * map.gridSize.y + map.originPoint.z;
            return res;
        }


        private void CheckTargetPoint() {
            int oldNum = GameData.Ins.InMatchData.completePoint.Value;
            int curComp = 0;
            foreach (var item in entitys.Values) {
                if (item.IsBox) {
                    var grid = map.GetGrid(item.GridPos);
                    (item as Box).EnableSelect(grid.IsTargetPoint);
                    if (grid.IsTargetPoint) {
                        curComp++;
                    }

                }
            }
            GameData.Ins.InMatchData.completePoint.Value = curComp;
            GlobalEvent.Ins.Publish<int,int>(GameEvent.CompletedNumChange,oldNum,curComp);
            if (curComp == GameData.Ins.InMatchData.totalPoint.Value) {
                GameData.Ins.Level = GameData.Ins.InMatchData.level.Value;    //完成当前关卡
                GlobalEvent.Ins.Publish<int>(GameEvent.CompletedLevel,GameData.Ins.InMatchData.level.Value);
                PanelManager.Ins.Open<CompletePanel>();

                ThirdManager.Ins.Analytics.LevelStart(GameData.Ins.Level.ToString());
            }
        }

        private void Clear() {
            foreach (var item in entitys.Values) {
                item.Release();
            }
            foreach (var item in mapObjs) {
                UObjectPoolMgr.Ins.Cahce(item);
            }
            mapObjs.Clear();
            entitys.Clear();
            modifys.Clear();
            map = null;
            GameData.Ins.InMatchData.Reset();
        }

        void Tick() {
            playerInput.Tick();
            mainCamera.Tick();
        }

        private bool isShowRemove = false;

        public bool IsShowRemove => isShowRemove;

        public void ShowRemoveOutline() {
            isShowRemove = !isShowRemove;
            playerInput.isCheckRayCast = isShowRemove;
            foreach (var item in entitys.Values) {
                if (item.IsDestructive) {
                    if (isShowRemove) {
                        (item as Destructive).ShowOutline();
                    } else {
                        (item as Destructive).HideOutline();
                    }

                }
            }
        }


    }

    public class Modify {
        public List<ModifyItem> items = new();

        public void Add(ModifyItem item) => items.Add(item);

        public static Modify Create(int id,Vector2Int gridPos) {
            Modify modify = new Modify();
            modify.items.Add(new ModifyItem(id,gridPos));
            return modify;
        }

        public static Modify Create(int id,Vector2Int gridPos,int id2,Vector2Int gridPos2) {
            Modify modify = new Modify();
            modify.items.Add(new ModifyItem(id,gridPos));
            modify.items.Add(new ModifyItem(id2,gridPos2));
            return modify;
        }

    }

    public class ModifyItem {
        public int id;
        public Vector2Int gridPos;
        public ModifyItem(int id,Vector2Int gridPos) {
            this.id = id;
            this.gridPos = gridPos;
        }

        public static ModifyItem Create(Entity entity) {
            return new ModifyItem(entity.Id,entity.GridPos);
        }
    }
}
