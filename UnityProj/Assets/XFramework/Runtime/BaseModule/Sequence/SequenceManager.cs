using System.Collections.Generic;

namespace XFramework {

    public class TaskManager : SingletonMono<TaskManager>, ILog {
        public string Tag => "SequenceManager";

        public void RunTasks(List<ITask> tasks) {
        }
    }
}