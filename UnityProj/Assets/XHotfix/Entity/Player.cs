using UnityEngine;
using XFramework;

namespace XHotfix {

    public enum MoveDir {
        Up, Down, Left, Right,
    }
    public class Player : Entity {
        public int curX;
        public int curY;

        public void Move(MoveDir dir) {
            Vector2Int pos = GridPos;
            Vector2Int moveDir = Vector2Int.zero;
            switch (dir) {
                case MoveDir.Up:
                    //moveDir = Vector2Int.up;
                    moveDir = Vector2Int.down;
                    break;
                case MoveDir.Down:
                    //moveDir = Vector2Int.down;
                    moveDir = Vector2Int.up;
                    break;
                case MoveDir.Left:
                    moveDir = Vector2Int.left;
                    break;
                case MoveDir.Right:
                    moveDir = Vector2Int.right;
                    break;
            }
            bool isMove = GameManager.Ins.Move(this,moveDir);
            if (isMove) {
                //XLog.Info("移动成功了，哈哈");
            } else {
                //XLog.Info("走不动了，哈哈");
            }

        }
        public override string GetPrefabName() {
            return "Player2";
        }
    }


}
