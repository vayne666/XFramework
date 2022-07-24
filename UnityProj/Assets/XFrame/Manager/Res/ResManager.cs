using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace XFrame {
    public class ResManager {
        IResLoader ResLoader { get; }
        public void Init() {

        }

        public void LoadAssets(string assetName) {
            ResLoader.LoadAsset(assetName);
        }
    }
}