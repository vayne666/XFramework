namespace XFramework {

    public abstract class Singleton<T> where T : Singleton<T>, new() {
        private static T instance;

        public static T Ins {
            get {
                instance ??= new T();
                return instance;
            }
        }
    }
}