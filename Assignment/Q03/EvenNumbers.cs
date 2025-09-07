using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Q03
{
    public static class EvenNumbers
    {
       public static List<int> even (List <int> number)
        {
            List<int> evennumber = new List<int>();
            
            foreach (var item in number)
            {
                if (item % 2 == 0) 
                {
                    evennumber.Add(item);
                }
            }
            return evennumber;
                
            
        }
    }
}
