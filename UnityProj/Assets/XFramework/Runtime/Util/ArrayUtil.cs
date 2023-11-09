using System.Collections;
namespace XFramework {

    public static class ArrayUtil {

        public static bool IsEmpty(IList list) {
            return (list == null || list.Count == 0);
        }

    }
}