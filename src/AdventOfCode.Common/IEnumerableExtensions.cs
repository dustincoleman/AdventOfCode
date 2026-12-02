using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Common
{
    public static class IEnumerableExtensions
    {
        public static Dictionary<T, int> Counts<T>(this IEnumerable<T> enumerable)
        {
            Dictionary<T, int> counts = new();
            foreach (T t in enumerable)
            {
                counts[t] = counts.GetValueOrDefault(t) + 1;
            }
            return counts;
        }

        public static T Product<T>(this IEnumerable<T> enumerable) where T : INumber<T>
        {
            return enumerable.Aggregate((x, y) => x * y);
        }
    }
}
