using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.example_2
{
    internal class Employee
    {
        public Employee(int id, string? name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Salary { get; set; }

       

        public override string ToString()
        {
            return $"Id = {Id} , Name = {Name} , Salary = {Salary}";
        }


        #region Operator overloading

        //public static bool operator == (Employee left , Employee Right)
        //{
        //    return (left.Id == Right.Id) && (left.Name == Right.Name) && (left.Salary == Right.Salary);
        //}


        //public static bool operator != (Employee left , Employee Right)
        //{
        //    return !left.Equals(Right);
        //}
        #endregion

        #region Equals and gethashcode

        public override bool Equals(object? obj)
        {
            Employee? employee = (Employee?)obj;   // explict casting 
                                                   // unsafe and may be throw exception runtime
            if (employee is not null)
                return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
            else
                return false;
        }


        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Salary);
        }

        #endregion







    }
}
