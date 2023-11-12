using UnityEngine;
using XFramework;

namespace XHotfix {
    public class PlayerInput {

        public bool isCheckRayCast = false;
        private int phyLayer = 0;
        private RaycastHit hitInfo;

        float minDis = 2;
        private Vector3 start;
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

        private void Move(MoveDir dir) {
            GameManager.Ins.player.Move(dir);
        }

        private void TickRayCast() {
            if (!isCheckRayCast) return;
            if (Input.GetKeyDown(KeyCode.Mouse0)) {
                CheckPhy();
            }
        }


        private void TickMove() {
            if (SystemUtil.IsMobile()) {
                if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended) {
                    CheckMove(Input.GetTouch(0).deltaPosition);
                }
            } else {
                TickKeyCode();
                if (Input.GetMouseButtonDown(0)) {
                    start = Input.mousePosition;
                }
                if (Input.GetMouseButtonUp(0) && start != Vector3.zero) {
                    CheckMove(Input.mousePosition - start);
                    start = Vector3.zero;
                }
            }

        }

        private void TickKeyCode() {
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

        private void CheckMove(Vector2 delta) {
            if (delta.sqrMagnitude < minDis) return;

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y)) {
                Move(delta.x > 0 ? MoveDir.Right : MoveDir.Left);
            } else {
                Move(delta.y > 0 ? MoveDir.Up : MoveDir.Down);
            }
        }
    }
}
