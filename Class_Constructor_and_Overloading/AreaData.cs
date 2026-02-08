using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Constructor_and_Overloading
{
    internal class AreaData
    {
       
         public void Area(double pi, double radius)
        {
            Console.WriteLine("Area of Circle is: " + (pi * radius * radius));
        }
        public void Area(double d)
        {
            Console.WriteLine("Area of Square is: " + (d * d));
        }
    }
}
