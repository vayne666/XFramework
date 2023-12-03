using System;
using XFramework;
namespace XHotfix {
    public class DialogInfo {
        public string title;
        public string message;
        public string confirmLable;
        public string cancelLable;
        public Action confirmHandle;
        public Action cancelHandle;
    }


    public static class CommonUI {

        public static void ShowTips(string message) {

        }

        public static void ShowDialog(DialogInfo dialogInfo) {

        }

    }
}
