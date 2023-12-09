using System;
using System.Collections.Generic;
using UnityEngine;
using X3rd;
using XFramework;

namespace XHotfix {


    public enum StoreType {
        None = 0,
        Map = 1,
        Player = 2,
        Box = 3,
    }


    public class GameData : Singleton<GameData> {

        public const int AdRewardNum = 2;


        private int level;
        public int Level {
            get {
                return level;
            }
            set {
                if (value >= level) {
                    level = value;
                    PrefsUtil.SetInt("CurLevel",value);
                    PrefsUtil.Save();
                }
            }
        }

        private bool Unlimited = false; //无限道具
        public int NextLevel => Level + 1;
        public int MaxLevel { get; set; } = 20;


        private int revokeItem;
        private int removeItem;

        public int RevokeItem {
            get { return revokeItem; }
            set {
                if (Unlimited) return;
                revokeItem = value;
                PrefsUtil.SetInt("RevokeItem",value);
                PrefsUtil.Save();
                XGlobalEvent.Ins.Publish<int>(GameEvent.RevokeItemChange,removeItem);
                Debug.Log($"RevokeItem num :{revokeItem}");
            }
        }
        public int RemoveItem {
            get { return removeItem; }
            set {
                if (Unlimited) return;
                removeItem = value;
                PrefsUtil.SetInt("RemoveItem",value);
                PrefsUtil.Save();
                XGlobalEvent.Ins.Publish<int>(GameEvent.RemoveItemChange,removeItem);
                Debug.Log($"removeItem num :{removeItem}");
            }
        }

        #region Skil

        public string Scene { get; set; } = "";

        public string Box { get; set; } = "";
        public string TargetPoint { get; set; } = "TargetPoint1";

        #endregion


        //public bool CanUseRevokeItem => Unlimited || RevokeItem > 0;
        public bool CanUseRevokeItem => true;
        public bool CanUseRemoveItem => Unlimited || RemoveItem > 0;


        public PersistentData PersistentData { get; private set; }

        public InMatchData InMatchData { get; private set; }

        public void Init() {
            PersistentData = PersistentData.CreateByFile();

            bool isFirst = PrefsUtil.GetInt("First",0) == 0;
            level = PrefsUtil.GetInt("CurLevel",0);
            RevokeItem = PrefsUtil.GetInt("RevokeItem",isFirst ? 5 : 0);
            RemoveItem = PrefsUtil.GetInt("RemoveItem",isFirst ? 5 : 0);
            InMatchData = new InMatchData();
            InMatchData.level.Value = level;
            if (!isFirst) {
                PrefsUtil.SetInt("First",1);
            }
            ThirdManager.Ins.Ads.OnPlayComplete += OnPlayComplete;
        }

        private void SaveItem() {

        }

        private void OnPlayComplete(System.Object data) {
            RemoveItem += AdRewardNum;
        }

    }

    public class PersistentData {
        public int scene;
        public int player;
        public int box;
        public int revokeItem;
        public int removeItem;
        public int level;
        public int goldNum;

        [NonSerialized]
        private const string FileName = "UGVyc2lzdGVudERhdGE=";
        private void Save() {
            var json = XJsonUtil.ToJson(this);
            XFileUtil.Save(AppConst.CombineCachePath(FileName),CommonUtil.EncodeBase64(json));
        }

        public static PersistentData CreateByDefault() {
            PersistentData persistentData = new PersistentData();
            persistentData.scene = 1;
            persistentData.player = 1;
            persistentData.box = 1;
            persistentData.revokeItem = 5;
            persistentData.removeItem = 5;
            return persistentData;
        }

        public static PersistentData CreateByFile() {
            var path = AppConst.CombineCachePath(FileName);
            var text = XFileUtil.ReadAllText(path);
            if (string.IsNullOrEmpty(text)) return CreateByDefault();
            var json = CommonUtil.DecodeBase64(text);
            return XJsonUtil.ToObject<PersistentData>(json);
        }

    }

    public class InMatchData {
        public IntProperty level;
        public IntProperty step;
        public IntProperty completePoint;
        public IntProperty totalPoint;
        public InMatchData() {
            level = XReferencePool.Get<IntProperty>();
            step = XReferencePool.Get<IntProperty>();
            completePoint = XReferencePool.Get<IntProperty>();
            totalPoint = XReferencePool.Get<IntProperty>();
        }

        public void Reset() {
            level.Value = 0;
            step.Value = 0;
            totalPoint.Value = 0;
            completePoint.Value = 0;
        }

        public void Release() {
            XReferencePool.Return(level);
            XReferencePool.Return(step);
            XReferencePool.Return(completePoint);
            XReferencePool.Return(totalPoint);
        }

    }

    public class ItemData {
        public int id;
        public int num;
    }

    public class ItemContainer {
        public List<ItemData> items = new List<ItemData>();

        public bool Exist(int id) {
            foreach (var item in items) {
                if (item.id == id) return true;
            }
            return false;
        }

        public ItemData GetItem(int id) {
            foreach (var item in items) {
                if (item.id == id) return item;
            }
            return null;
        }

        public void AddItem(ItemData data) {
            var item = GetItem(data.id);
            if (item != null) {
                item.num += data.num;
            } else {
                items.Add(data);
            }
        }

        public void AddItem(int id,int num) {
            var item = GetItem(id);
            if (item != null) {
                item.num += num;
            } else {
                items.Add(new ItemData { id = id,num = num });
            }
        }

        public void RemoveItem(int id,int num = 1) {
            var item = GetItem(id);
            if (item != null) {
                item.num -= num;
                if (item.num <= 0) {
                    items.Remove(item);
                }
            }
        }
    }
}