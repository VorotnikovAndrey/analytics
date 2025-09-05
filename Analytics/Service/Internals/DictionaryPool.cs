using System.Collections.Generic;

namespace Services.Analytics.Service.Internals
{
    internal static class DictionaryPool
    {
        private static readonly Stack<Dictionary<string, object>> stack = new();

        public static Dictionary<string, object> Get()
        {
            if (stack.Count <= 0)
            {
                return new Dictionary<string, object>(8);
            }
            
            var d = stack.Pop();
            d.Clear();
            
            return d;
        }

        public static void Release(Dictionary<string, object> d)
        {
            if (d == null)
            {
                return;
            }

            d.Clear();
            stack.Push(d);
        }
    }
}