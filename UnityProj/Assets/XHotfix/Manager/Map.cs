
using Newtonsoft.Json;
using System;
using UnityEngine;
using XFramework;
namespace XHotfix {

    [Flags]
    public enum GridType {
        Ground = 0,
        Obstacle = 1 << 1,
        Destructive = 1 << 2,
        Box = 1 << 3,
        TargetPoint = 1 << 4,
        BornPoint = 1 << 5,
    }


    [System.Serializable]
    public class Map {
        public int Level;
        public SimpleVector3 originPoint;
        public SimpleVector3 gridSize;

        public Grid[,] grids;

        public static Map CreateEmpty() {
            Map map = new();
            map.originPoint = SimpleVector3.Zero;
            map.gridSize = SimpleVector3.One;
            map.grids = new Grid[10,10];
            for (int i = 0; i < 10; i++) {
                for (int j = 0; j < 10; j++) {
                    var gird = new Grid();
                    gird.gridType = GridType.Ground;
                    map.grids[i,j] = gird;
                }
            }
            return map;
        }

        public Grid GetGrid(int x,int y) {
            if (x < 0 || y < 0 || x >= grids.GetLength(0) || y >= grids.GetLength(1)) return null;
            return grids[x,y];
        }

        public Grid GetGrid(Vector2Int pos) {
            return GetGrid(pos.x,pos.y);
        }

        public void Foreach(Action<Grid,Vector2Int> handler) {
            var row = grids.GetLength(0);
            var col = grids.GetLength(1);
            for (int i = 0; i < row; i++) {
                for (int j = 0; j < col; j++) {
                    var gird = grids[i,j];
                    handler.Invoke(gird,new Vector2Int(i,j));
                }
            }
        }

#if UNITY_EDITOR

#endif
    }

    [Serializable]
    public class Grid {
        public GridType gridType;
        [JsonIgnore]
        public bool IsTargetPoint => (gridType & GridType.TargetPoint) != 0;
        [JsonIgnore]
        public bool IsPlayer => (gridType & GridType.BornPoint) != 0;
        [JsonIgnore]
        public bool IsObstacle => (gridType & GridType.Obstacle) != 0;
        [JsonIgnore]
        public bool IsDestructive => (gridType & GridType.Destructive) != 0;
        [JsonIgnore]
        public bool IsBox => (gridType & GridType.Box) != 0;


        public void Destructive() {
            gridType &= ~GridType.Destructive;
        }

        public bool IsWalkable() {
            return (gridType & GridType.Obstacle) == 0 && (gridType & GridType.Destructive) == 0;
        }

        public bool IsWalkableAndBox() {
            return (gridType & GridType.Obstacle) == 0 && (gridType & GridType.Destructive) == 0 && (gridType & GridType.Box) == 0;
        }


    }


}