using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample_Intreturntypemethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            Console.WriteLine("enter your number");
            //pass the dynamic value from commandprompt.
            int n = int.Parse(Console.ReadLine());
            int res = obj.sqr(n);
            Console.WriteLine("square is:" + res);
            int res1 = obj.cube(n);
            Console.WriteLine("cube is:" + res1);
            Console.ReadLine();
        }
    }
}
/*output:

enter your number
10
square is:100
cube is:1000
*/