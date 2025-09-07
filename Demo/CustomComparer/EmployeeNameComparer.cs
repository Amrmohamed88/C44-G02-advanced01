using Demo.example_2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.CustomComparer
{
    internal class EmployeeNameComparer : IComparer<Employee>
    {
        public int Compare(Employee? emp01, Employee? emp02)
        {
            if (ReferenceEquals(emp01, emp02)) return 0;
            if (emp01 is null) return -1;
            if (emp02 is null) return 1;
            return string.Compare(emp01.Name, emp02.Name, StringComparison.OrdinalIgnoreCase);
        }
    }
}
