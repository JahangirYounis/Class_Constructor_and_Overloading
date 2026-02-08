using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Constructor_and_Overloading
{
    internal class Calculator
    {
        public int Addition(int a, int b)
        {
            Console.WriteLine($"Addition of {a} and {b} is: " + (a + b));
            return 1;
        }

        public double Addition(int a, double b)
        {
            Console.WriteLine($"Addition of {a} and {b} is: " + (a + b));
            return 1;
        }

        public double Addition(double a, int b)
        {
            Console.WriteLine($"Addition of {a} and {b} is: " + (a + b));
            return 1;
        }

        public double Addition(double  a, double b)
        {
            Console.WriteLine($"Addition of {a} and {b} is: " + (a + b));
            return 1;
        }
    }
}
