using Demo.example_2;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.CustomEqualityComparer
{
    internal class EmployeeName : IEqualityComparer<Employee>
    {
        // x == y => same object => retrun true
        // x , y are null => retrun false
        // x is null => true
        // y is null => true
        // x != y 
        // x.name == y.name => true 
        // x.name != y.name => false 
        public bool Equals(Employee? x, Employee? y)
        {
            if (ReferenceEquals(x , y )) return true;
            if (x is null || y is null) return false;
            return string.Equals(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
        }

        public int GetHashCode([DisallowNull] Employee obj)
        {
            return obj.Name is null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(obj.GetHashCode);
        }
    }
}
