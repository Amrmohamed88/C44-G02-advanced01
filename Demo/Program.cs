using Demo.CustomComparer;
using Demo.CustomEqualityComparer;
using Demo.example_2;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Generic 
            //int A = 10, B = 20;
            //Console.WriteLine(A);
            //Console.WriteLine(B);

            //Console.WriteLine("==========");

            //Helper.swap(ref A , ref B);

            //Console.WriteLine(A);
            //Console.WriteLine(B);

            //decimal M = 10.5M , L = 12.5M;

            //Console.WriteLine(M);
            //Console.WriteLine(L);

            //Helper.swap(ref M , ref L);  // invaild 

            //int A = 10, B = 20;
            //Console.WriteLine(A);
            //Console.WriteLine(B);

            //Console.WriteLine("==========");

            //Helper.swap<int>(ref A, ref B);

            //Console.WriteLine(A);
            //Console.WriteLine(B);

            //decimal M = 10.5M, L = 12.5M;

            //Console.WriteLine(M);
            //Console.WriteLine(L);

            //Helper.swap<decimal>(ref M, ref L);

            //Console.WriteLine(M);
            //Console.WriteLine(L);


            #endregion

            #region Example 02
            //int[] number = { 10, 20, 30, -21, -25, 102 };
            //int value = 10;
            //int index = Helper.LinerSearch<int>(number, value);
            //Console.WriteLine($"{value} \n {index}");


            //decimal[] number02 = { 10, 20, 30, -21, -25, 102 };
            //int value02 = 10;
            //int index02 = Helper.LinerSearch<decimal>(number02, value02);
            //Console.WriteLine($"{value} \n {index}");


            //Employee employee = new Employee(10, "amr", 7000);
            //Employee employee02 = new Employee(10, "amr", 7000);

            //if (employee.Equals (employee02)) // as employee is struct and == operator overloading 
            //    Console.WriteLine("emp is equals emp02");
            //else
            //    Console.WriteLine("emp is not equals emp02");

            //Employee[] employees =
            //{
            //    new Employee (10 , "sasa" , 5000),
            //    new Employee (20 , "amr" , 5000),
            //    new Employee (30 , "ali" , 5000),
            //    new Employee (40 , "omar" , 5000)
            //};

            //Employee employee = new Employee(20, "amr", 5000);
            //int index = Helper.LinerSearch(employees, employee);
            //Console.WriteLine($"index of {employee} is {index}");

            #endregion
            #region Equals and gethashcode 
            //Employee emp01 = new Employee(10 , "amr" , 1000);
            //Employee emp02 = new Employee(10 , "amr" , 1000);

            //string message = emp01.Equals(obj : emp02) ? "Equals" : "not equals";
            //Console.WriteLine(message);

            //Console.WriteLine($"emp01{emp01.GetHashCode()}");
            //Console.WriteLine($"emp02{emp02.GetHashCode()}");


            //HashSet<Employee> employees = new HashSet<Employee>();

            //Employee emp01 = new Employee(10, "amr", 1000);
            //Employee emp02 = new Employee(10, "amr", 1000);
            //employees.Add(emp01);

            //Console.WriteLine(emp01.Equals(emp02));
            //Console.WriteLine(employees.Contains(emp02)); 
            #endregion
            #region is operator and as operator

            //Employee employee01 = new Employee(10 , "amr" , 1000000);
            //Employee employee02 = new Employee(10 , "amr" , 1000000);

            //Console.WriteLine(employee01.Equals(employee02));

            //Employee employee03 = null;
            //Employee employee04 = new Employee(10, "ali", 1000000); 

            //Console.WriteLine(employee03?.Equals(employee04));

            //Employee employee03 = new Employee(10, "ali", 1000000); ;
            //Employee employee04 = null; 

            //Console.WriteLine(employee03?.Equals(employee04)); 

            #endregion
            #region IEquatable (Generic)

            //Employee emp1 = new Employee(1 , "amr" , 1000);
            //Employee emp2 = new Employee(1 , "amr" , 1000);
            //Employee emp3 = new Employee(1 , "ali" , 1000);

            //Console.WriteLine(emp1.Equals(emp2));
            //Console.WriteLine(emp2.Equals(emp3));

            //HashSet<Employee> employees = new HashSet<Employee>();
            //employees.Add(emp1);
            //Console.WriteLine(employees.Contains(emp2));
            #endregion
            #region IEquailty Comparer 
            // search on employee by name 

            //Employee[] employee =
            //{
            //    new Employee (10 , "sasa" , 5000),
            //    new Employee (20 , "amr" , 5000),
            //    new Employee (30 , "ali" , 5000),
            //    new Employee (40 , "omar" , 5000)
            //};

            //Employee employees = new Employee(0, "amr", 0);

            //int index = Helper<Employee>.LinerSearch(employee, employees,new EmployeeName () );
            //Console.WriteLine($"{employees} is {index}");



            // search on employee by Id

            // Employee[] employee =
            //{
            //     new Employee (10 , "sasa" , 5000),
            //     new Employee (20 , "amr" , 5000),
            //     new Employee (30 , "ali" , 5000),
            //     new Employee (40 , "omar" , 5000)
            // };

            // Employee employees = new Employee(20, null, 0);

            // int index = Helper<Employee>.LinerSearch(employee, employees, new EmployeeId());
            // Console.WriteLine($"{employees} is {index}");
            #endregion
            #region Bubble Sort

            //int[] numbers = { 10, 5, 7, 9, 1, 2, 4, 6, 3 };
            //Helper<int>.bublesort(numbers);

            //foreach (int item in numbers)
            //{
            //    Console.WriteLine(item);
            //}

            //Employee[] employees =
            //{
            //     new Employee (10 , "sasa" , 5000),
            //    new Employee (20 , "amr" , 4000),
            //    new Employee (30 , "ali" , 1000),
            //    new Employee (40 , "omar" , 2000)
            //};

            //Helper<Employee>.bublesort(employees);

            //foreach (Employee item in employees)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Icomparer (desc by name )

           // Employee[] employees =
           //{
           //      new Employee (10 , "sasa" , 5000),
           //     new Employee (20 , "amr" , 4000),
           //     new Employee (30 , "ali" , 1000),
           //     new Employee (40 , "omar" , 2000)
           // };

           // Helper<Employee>.bublesort(employees, new EmployeeNameComparer());

           // foreach (Employee item in employees)
           // {
           //     Console.WriteLine(item);
           // }


            #endregion

        }
    }
}
