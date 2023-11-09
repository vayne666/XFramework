using UnityEngine;
using XFramework;

namespace XHotfix {
    public class PlayerInput {

        int phyLayer = 0;
        RaycastHit hitInfo;
        public bool isCheckRayCast = false;
        public PlayerInput() {
            phyLayer = LayerMask.GetMask("Phy");
        }



        private void CheckPhy() {
            if (UIUtil.IsSelectedUI) return;
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray,out hitInfo,100,phyLayer)) {
                var name = hitInfo.transform.name;
                GameManager.Ins.RemoveEntity(int.Parse(name));
            }
            GameManager.Ins.ShowRemoveOutline();
        }

        public void Tick() {
            if (GameManager.Ins.player == null) return;
            TickMove();
            TickRayCast();
        }

        private void TickMove() {
            if (Input.GetKeyDown(KeyCode.W)) {
                Move(MoveDir.Up);
            }
            if (Input.GetKeyDown(KeyCode.S)) {
                Move(MoveDir.Down);
            }
            if (Input.GetKeyDown(KeyCode.D)) {
                Move(MoveDir.Right);
            }
            if (Input.GetKeyDown(KeyCode.A)) {
                Move(MoveDir.Left);
            }
        }

        private void Move(MoveDir dir) {
            GameManager.Ins.player.Move(dir);
        }

        private void TickRayCast() {
            if (!isCheckRayCast) return;
            if (Input.GetKeyDown(KeyCode.Mouse0)) {
                CheckPhy();
            }
        }
    }
}
