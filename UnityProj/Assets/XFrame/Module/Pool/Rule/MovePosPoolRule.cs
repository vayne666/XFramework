using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace XFrame {
    internal class MovePosPoolRule : IPoolRule {

        private static Vector3 showPos = new(0, 0, 0);
        private static Vector3 hidePos = new(10000, 10000, 10000);

        public void Get(GameObject go) {
            go.transform.position = showPos;
        }

        public void Return(GameObject go) {
            go.transform.position = hidePos;
        }
    }
}
