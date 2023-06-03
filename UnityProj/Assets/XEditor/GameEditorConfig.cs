using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sirenix.Utilities;
using Sirenix.OdinInspector;
using UnityEditor;

namespace XEditor {

    [GlobalConfig("Assets/EditorConfig/")]
    public class GameEditorConfig : GlobalConfig<GameEditorConfig> {

        [LabelText("是否使用Hash命名Bundle")]
        public bool isBundleHashName;

        //public List<Channel> channels
    }




}
