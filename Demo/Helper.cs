using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static class Helper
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

        public static int LinerSearch<T>(T []? Arr, T value)  
        {
            if (Arr?.Length > 0 && value is not null )
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    if (value.Equals(Arr[i]))
                        return i;
                }               
            }           
                return -1;           
        }
    }
}
