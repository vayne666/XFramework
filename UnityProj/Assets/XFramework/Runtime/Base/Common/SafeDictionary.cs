using System.Collections.Generic;

namespace XFramework {

    public class SafeDictionary<TKey, TValue> : Dictionary<TKey,TValue> {

        public new TValue this[TKey key] {
            set {
                base[key] = value;
            }
            get {
                TryGetValue(key,out TValue value);
                return value;
            }
        }
    }
}