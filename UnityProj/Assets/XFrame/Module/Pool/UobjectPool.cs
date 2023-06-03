using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFrame {
    public class UobjectPool : Singleton<UobjectPool>, ILog {
        public string Tag => nameof(UobjectPool);


        public override void Init() {

        }
        public GameObject Get(string assetName) {
            return null;
        }

        public GameObject Get(string assetName,Transform parent) {
            return null;
        }


        public void GetAsync(string assetName,Action<GameObject> onComplete) {

        }

        public void GetAsync(string assetName,Transform parent,Action<GameObject> onComplete) {

        }



        public void Return(GameObject obj) {
        }


        private void CreatePool() {

        }

        public override void UnInit() {
            throw new NotImplementedException();
        }

        public void Tick() {
            throw new NotImplementedException();
        }
    }







}
