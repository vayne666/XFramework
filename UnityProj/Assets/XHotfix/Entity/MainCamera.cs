using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XFramework;
namespace XHotfix {
    public class MainCamera {
        private Camera mainCamera;
        private Transform target;
        private Transform cameraTrs;
        public float yOffset = 12f;
        public float zOffset = 4f;
        public float speed = 3f;


        public MainCamera() {
            mainCamera = Camera.main;
            cameraTrs = mainCamera.transform;

        }


        public void BindTarget(Transform traget) {
            this.target = traget;
        }

        public void Tick() {
            if (target == null) return;
            var targetPos = target.position;
            targetPos.y += yOffset;
            targetPos.z -= zOffset;
            if (cameraTrs.position != targetPos) {
                cameraTrs.position = Vector3.Lerp(cameraTrs.position,targetPos,Time.deltaTime * speed);
            }
        }
    }
}
