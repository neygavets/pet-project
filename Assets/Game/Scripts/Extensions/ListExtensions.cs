using System;
using System.Collections.Generic;
using System.Linq;
using Random = UnityEngine.Random;

namespace Game.Extensions
{
    public static class ListExtensions
    {
        public static void Shuffle<T>(this IList<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = Random.Range(0, n);
                (list[k], list[n]) = (list[n], list[k]);
            }
        }

        public static T GetRandom<T>(this IList<T> list)
        {
            var copy = list.ToArray();
            for (int i = 0; i < 10; i++)
            {
                copy.Shuffle();
            }

            return copy.FirstOrDefault();
        }

        public static IEnumerable<T> GetRandom<T>(this IList<T> list, int count)
        {
            var copy = list.ToArray();
            for (int i = 0; i < 10; i++)
            {
                copy.Shuffle();
            }

            return copy.Take(count);
        }

        public static bool IsNullOrEmpty<T>(this IList<T> list)
        {
            return list == null || list.IsEmpty();
        }

        public static bool IsEmpty<T>(this IList<T> list)
        {
            return list.Count == 0;
        }

        public static bool Contains<T>(this IList<T> self, T elementToFind)
        {
            return IndexOf(self, elementToFind) >= 0;
        }

        public static int IndexOf<T>(this IList<T> self, T elementToFind)
        {
            var count = self.Count;

            for (var i = 0; i < count; i++)
            {
                if (Equals(self[i], elementToFind))
                    return i;
            }

            return -1;
        }

        public static void Each<T>(this IEnumerable<T> collection, Action<T> action = null)
        {
            foreach (var elem in collection)
            {
                action?.Invoke(elem);
            }
        }
    }
}
