using System;
using XFramework;
namespace XHotfix {
    public class DialogInfo {
        public string title;
        public string message;
        public string confirmText;
        public string cancelText;
        public Action confirmHandler;
        public Action cancelHandler;
    }


    public static class CommonUI {
        private static TipsPanel tipsPanel;
        private static DialogPanel dialogPanel;

        public const string CommonTitle = "Common_Title";
        public const string CommonConfirmText = "Common_Confirm";
        public const string CommonCancelText = "Common_Cancel";

        public static void ShowTips(string message) {
            if (tipsPanel == null) {
                tipsPanel = PanelManager.Ins.Open<TipsPanel>(() => {
                    PanelManager.Ins.GetPanel<TipsPanel>().ShowTips(message);
                });
                return;
            }
            tipsPanel.ShowTips(message);
        }

        public static void ClearTips() {
            tipsPanel?.Clear();
        }

        public static void ShowDialog(DialogInfo dialogInfo) {
            PanelManager.Ins.Open<DialogPanel>(null,dialogInfo);
        }

        public static void ShowDialog(string message,Action confirmHandler) {
            DialogInfo dialogInfo = new DialogInfo() {
                title = XI18n.Ins.GetText(CommonTitle),
                confirmText = XI18n.Ins.GetText(CommonConfirmText),
                message = XI18n.Ins.GetText(message),
                confirmHandler = confirmHandler
            };
            ShowDialog(dialogInfo);
        }

        public static void ShowDialog(string message,Action confirmHandler,Action cancelHandler) {
            DialogInfo dialogInfo = new DialogInfo() {
                title = XI18n.Ins.GetText(CommonTitle),
                confirmText = XI18n.Ins.GetText(CommonConfirmText),
                cancelText = XI18n.Ins.GetText(CommonCancelText),
                message = XI18n.Ins.GetText(message),
                confirmHandler = confirmHandler,
                cancelHandler = cancelHandler,
            };
            ShowDialog(dialogInfo);
        }
    }
}
