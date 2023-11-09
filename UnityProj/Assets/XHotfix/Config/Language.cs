using System;
using System.Collections.Generic;
using XFramework;

public class Language {
    ByteBuff buff = null;
    private Dictionary<int, LanguageItem> items = null;
	public LanguageItem this[int index] => GetItem(index);
    public Dictionary<int, LanguageItem> Items {
        get {
            if (items == null) {
                ReadTable();
            }
            return items;
        }
    }

    public LanguageItem GetItem(int key) {
        if (!Items.TryGetValue(key, out LanguageItem item)) {
            ConfigManifest.OnError?.Invoke($"table: Language : not find key : {key}");
        }
        return item;
    }
	
    private void ReadTable() {
        if(buff == null) {
            buff = new ByteBuff(ConfigManifest.OnLoadTable("Language"));
        }
        int count = buff.ReadUshort();
        items = new Dictionary<int, LanguageItem>(count);
        for (int i = 0; i < count; i++) {
            var item = new LanguageItem();
            item.ReadLine(buff);
            items[item.Id] = item;
        }
		buff.Dispose();
    }
    public class LanguageItem {

        ///<summary>
        ///ID
        ///</summary>
        public int Id { get; private set; }
        ///<summary>
        ///中文
        ///</summary>
        public string ZH_CN { get; private set; }
        ///<summary>
        ///英语
        ///</summary>
        public string EN { get; private set; }
        ///<summary>
        ///繁体
        ///</summary>
        public string ZH_TW { get; private set; }

        public void ReadLine(ByteBuff buff) {
            Id = buff.ReadInt();
            ZH_CN = buff.ReadString();
            EN = buff.ReadString();
            ZH_TW = buff.ReadString();

        }
    } 
}