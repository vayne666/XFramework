using UnityEngine;
namespace XFrame {
    public class GameConfig : GlobalConfig<GameConfig> {
        public bool isEditorAsset;
        public UpdateMode updateMode;
        public LogType logType;
        public Language language;
        public string buildTime;
        public bool isLogPanel;
        public int fakerLoading;
    }
}