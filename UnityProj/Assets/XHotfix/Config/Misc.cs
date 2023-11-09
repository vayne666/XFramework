using System;
using System.Collections.Generic;
using XFramework;

public class Misc {
    ByteBuff buff = null;
    private Dictionary<string, MiscItem> items = null;
	public MiscItem this[string index] => GetItem(index);
    public Dictionary<string, MiscItem> Items {
        get {
            if (items == null) {
                ReadTable();
            }
            return items;
        }
    }

    public MiscItem GetItem(string key) {
        if (!Items.TryGetValue(key, out MiscItem item)) {
            ConfigManifest.OnError?.Invoke($"table: Misc : not find key : {key}");
        }
        return item;
    }
	
    private void ReadTable() {
        if(buff == null) {
            buff = new ByteBuff(ConfigManifest.OnLoadTable("Misc"));
        }
        int count = buff.ReadUshort();
        items = new Dictionary<string, MiscItem>(count);
        for (int i = 0; i < count; i++) {
            var item = new MiscItem();
            item.ReadLine(buff);
            items[item.Key] = item;
        }
		buff.Dispose();
    }
    public class MiscItem {

        ///<summary>
        ///Key
        ///</summary>
        public string Key { get; private set; }
        ///<summary>
        ///数值值
        ///</summary>
        public int IntValue { get; private set; }
        ///<summary>
        ///字符串值
        ///</summary>
        public string StringValue { get; private set; }

        public void ReadLine(ByteBuff buff) {
            Key = buff.ReadString();
            IntValue = buff.ReadInt();
            StringValue = buff.ReadString();

        }
    } 
}