using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sirenix.Utilities;
using Sirenix.OdinInspector;
using UnityEditor;

namespace XFramework.Editor {

    [GlobalConfig(EditorConst.EditorConfigPath)]
    public class GameEditorConfig : Sirenix.Utilities.GlobalConfig<GameEditorConfig> {

        [LabelText("是否使用Hash命名Bundle")]
        public bool isBundleHashName;

        //public List<Channel> channels
    }




}
