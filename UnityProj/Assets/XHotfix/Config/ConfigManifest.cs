using System;
using System.Collections.Generic;
public class ConfigManifest {
	public static Action<string> OnError;
    public static Func<string,byte[]> OnLoadTable;

    public static Store StoreCfg { get; private set; }
    public static Language LanguageCfg { get; private set; }
    public static Misc MiscCfg { get; private set; }

	public static void Init(){
        StoreCfg =new Store();
        LanguageCfg =new Language();
        MiscCfg =new Misc();

	}
}