using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Q01
{
    internal class Range <T> where T : IComparable<T>
    {
        public T maximum { get; set; }
        public T minimum { get; set; }

        public Range(T minimum, T maximum)
        {
            this.minimum = minimum;
            this.maximum = maximum;
        }

        public bool IsInRange (T value)
        {
            return value.CompareTo(minimum) >= 0 && value.CompareTo(maximum) <= 0;
        }

        public T Length ()
        {
            dynamic x = minimum;
            dynamic y = maximum;
            return x - y; 
        }
    }
}
