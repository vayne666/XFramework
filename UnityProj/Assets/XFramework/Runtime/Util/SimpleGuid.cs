namespace XFramework {
    public class SimpleGuid {
        private long id = 0;
        public long Guid {
            get {
                id++;
                return id;
            }
        }

        public void Reset() => id = 0;
    }
}
