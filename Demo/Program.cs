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
            //int index = Helper.LinerSearch<int>(number , value);
            //Console.WriteLine($"{value} \n {index}");


            //decimal [] number02 = { 10, 20, 30, -21, -25, 102 };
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

            //Employee emp01 = new Employee(10 , "amr" , 1000);
            //Employee emp02 = new Employee(10 , "amr" , 1000);

            //string message = emp01.Equals(obj : emp02) ? "Equals" : "not equals";
            //Console.WriteLine(message);

            //Console.WriteLine($"emp01{emp01.GetHashCode()}");
            //Console.WriteLine($"emp02{emp02.GetHashCode()}");


            HashSet<Employee> employees = new HashSet<Employee>();

            Employee emp01 = new Employee(10, "amr", 1000);
            Employee emp02 = new Employee(10, "amr", 1000);
            employees.Add(emp01);

            Console.WriteLine(emp01.Equals(emp02));
            Console.WriteLine(employees.Contains(emp02));

        }
    }
}
