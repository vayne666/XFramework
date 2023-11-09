using System;
using System.Collections.Generic;
using XFramework;

public class Store {
    ByteBuff buff = null;
    private Dictionary<int, StoreItem> items = null;
	public StoreItem this[int index] => GetItem(index);
    public Dictionary<int, StoreItem> Items {
        get {
            if (items == null) {
                ReadTable();
            }
            return items;
        }
    }

    public StoreItem GetItem(int key) {
        if (!Items.TryGetValue(key, out StoreItem item)) {
            ConfigManifest.OnError?.Invoke($"table: Store : not find key : {key}");
        }
        return item;
    }
	
    private void ReadTable() {
        if(buff == null) {
            buff = new ByteBuff(ConfigManifest.OnLoadTable("Store"));
        }
        int count = buff.ReadUshort();
        items = new Dictionary<int, StoreItem>(count);
        for (int i = 0; i < count; i++) {
            var item = new StoreItem();
            item.ReadLine(buff);
            items[item.Id] = item;
        }
		buff.Dispose();
    }
    public class StoreItem {

        ///<summary>
        ///Id
        ///</summary>
        public int Id { get; private set; }
        ///<summary>
        ///类型
        ///</summary>
        public int Type { get; private set; }
        ///<summary>
        ///name
        ///</summary>
        public int Name { get; private set; }
        ///<summary>
        ///价格
        ///</summary>
        public int Price { get; private set; }
        ///<summary>
        ///说明(语言表ID)
        ///</summary>
        public int Desc { get; private set; }
        ///<summary>
        ///资源路径
        ///</summary>
        public string Path { get; private set; }

        public void ReadLine(ByteBuff buff) {
            Id = buff.ReadInt();
            Type = buff.ReadInt();
            Name = buff.ReadInt();
            Price = buff.ReadInt();
            Desc = buff.ReadInt();
            Path = buff.ReadString();

        }
    } 
}