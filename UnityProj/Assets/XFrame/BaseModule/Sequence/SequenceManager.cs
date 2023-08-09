using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XFrame {
    public class TaskManager : SingletonMono<TaskManager>, ILog {
        public string Tag => "SequenceManager";
        public void RunTasks(List<ITask> tasks) {

        }

    }
}
