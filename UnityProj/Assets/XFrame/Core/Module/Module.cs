namespace XFrame {
    public abstract class Module<T> : ILog where T : class, new() {
        private static T _instance;

        public static T Instance {
            get {
                if (_instance == null) {
                    _instance = new T();
                    XLog.LogError($"{typeof(T)} not create");
                }

                return _instance;
            }
        }

        public abstract string Tag { get; }

        //protected Module() {
        //    _instance = this as T;
        //}

    }
}
