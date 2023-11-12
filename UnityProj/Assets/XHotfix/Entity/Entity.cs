using UnityEngine;
using XFramework;
namespace XHotfix {

    public enum EntityType {
        None = 0,
        Obstacle,
        Destructive,
        Box,
        Player,
    }

    public class Entity {

        public GameObject gameObject;
        public Transform transform;
        public EntityType entityType;



        public bool IsObstacle => entityType == EntityType.Obstacle || entityType == EntityType.Destructive;
        public bool IsBox => entityType == EntityType.Box;
        public bool IsDestructive => entityType == EntityType.Destructive;
        public Vector3 Position {
            get { return transform.position; }
            set { transform.position = value; }
        }
        public const string PathFormat = "Prefab/{0}.prefab";
        /// <summary>
        /// 当前所处的格子坐标
        /// </summary>
        public Vector2Int GridPos;

        public int Id { get; set; }
        public Entity() {

        }


        public virtual void Release() {
            entityType = EntityType.Obstacle;
            GridPos = Vector2Int.zero;
            Id = 0;
            //GameObject.Destroy(gameObject);
            if (gameObject != null) {
                UObjectPoolMgr.Ins.Cahce(gameObject);
            }
        }

        public virtual string GetPrefabName() {
            return "";
        }

        public virtual void LoadModel() {
            var name = string.Format(PathFormat,GetPrefabName());
            Debug.Log(name);
            var go = UObjectPoolMgr.Ins.Get(name);

            //var prefab = XEngine.ResLoader.Load<GameObject>(string.Format(PathFormat,name));
            //var go = GameObject.Instantiate(prefab);
            go.name = Id.ToString();
            gameObject = go;
            transform = go.transform;
            LoadModelComplete();
        }

        public virtual void LoadModelComplete() {

        }
    }
}
