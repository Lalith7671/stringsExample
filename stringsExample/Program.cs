using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stringsExample
{
   
    internal class Program
    {
        static void Main(string[] args)
        {
            apply();
           
        }
        internal static void apply()
        {
            int a = 10;
             a = 20;
            string str = "apple";
            str = "orange";
            string strr = String.Concat("welcome","to c#");
            Console.WriteLine(a);
            Console.WriteLine(str);
            Console.WriteLine(strr);
        }
    }
    
}
