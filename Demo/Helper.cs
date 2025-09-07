using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static class Helper <T> where T : IEquatable<T> , IComparable<T>
    {
        //public static void swap(ref int x, ref int y)
        //{
        //    int temp = x;
        //    x = y;
        //    y = temp;
        //}
        public static void swap <T>(ref T x, ref T y)
        {
            T temp = x;
            x = y;
            y = temp;
        }

        #region method linersearch
        public static int LinerSearch<T>(T[]? Arr, T value, IEqualityComparer<T> comparer)
        {
            if (Arr?.Length > 0 && value is not null)
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    // if (value.Equals(Arr[i]))
                    if (comparer.Equals(Arr[i], value))
                        return i;
                }
            }
            return -1;
        }
        #endregion
        #region method bubble sort 

        public static void bublesort (T[] arr , IComparer <T> comparer)
        {
            if (arr is null) return;
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (comparer.Compare(arr[j],arr[j+1]) > 0)
                    Helper<T>.swap(ref arr[j], ref arr[j + 1]);
                }
            }
        }


        #endregion
    }
}
