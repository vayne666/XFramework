
namespace XFrame {
    public abstract class Module<T> where T : Module<T>, ILog, new() {
        private static T _instance;

        public static T Ins {
            get {
                if (_instance == null) {
                    _instance = new T();
                    _instance.Init();
                }

                return _instance;
            }
        }

        public abstract string Tag { get; }


        public abstract void Init();
        public abstract void UnInit();


    }







    
}
