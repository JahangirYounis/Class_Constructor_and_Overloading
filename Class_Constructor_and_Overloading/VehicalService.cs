using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Constructor_and_Overloading
{
    public class VehicalService
    {
        Vehical veh = new Vehical();
        public void getVehical()
        {
            Console.WriteLine(veh.VehicalNumber);
            Console.WriteLine(veh.VehicalType);
            Console.WriteLine(veh.Color);
            Console.WriteLine(veh.Model);
        }
    }
}
