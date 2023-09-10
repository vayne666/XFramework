using UnityEngine;
using XFramework;

namespace XHotfix {

    public class GameData : Singleton<GameData> {
        private int level;
        public int Level {
            get {
                return level;
            }
            set {
                level = value;
                PrefsUtil.SetInt("CurLevel",value);
                PrefsUtil.Save();
            }
        }

        public int MaxLevel { get; set; } = 50;


    }
}