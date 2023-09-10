using XFramework;
namespace XHotfix {
    public class MapManager : Singleton<MapManager> {
        private Map currentMap;
        public void LoadMap(int level) {

        }

        public void ResetMap() {

        }


    }

    public class Map {
        Grid[,] grids;
        public Map(byte[] data) {

        }
        public void IsWalkable(int x,int y) {

        }


    }
    public class Grid {

    }
}
