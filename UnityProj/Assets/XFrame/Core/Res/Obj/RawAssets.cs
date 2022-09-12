using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XFrame {
    public class RawAssets : ResObj {
        public override bool IsDone => false;

        public override float Progress => 1;

        public override void Load() {
            base.Load();
        }

        public override void LoadAsync() {
            base.LoadAsync();

        }

        public override void OnClear() {

        }
    }

}