using System;

namespace XFrame {
    public struct VersionCode {
        public int version;

        public VersionCode(int value) {
            version = value;
        }
        //1 3 4
        //10010001
        public int BigValue { get { return version / 10000000; } }
        public int MidValue { get { return version / 10000 % 1000; } }
        public int SmallValue { get { return version % 1000; } }


        public override string ToString() {
            return $"{BigValue}.{MidValue}.{SmallValue}";
        }

       
    }
}
