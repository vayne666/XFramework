using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XHotfix {
    public class PanelManager {

        Dictionary<string, Panel> panels = new Dictionary<string, Panel>();



        List<string> backPanels = new List<string>();

        public T Open<T>(object param) where T : Panel {
            return null;
        }

        public void Destroy<T>() where T : Panel {
        }


        public void Back() {

        }

    }
}
