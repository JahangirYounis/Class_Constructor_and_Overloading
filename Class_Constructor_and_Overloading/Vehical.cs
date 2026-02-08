using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Class_Constructor_and_Overloading
{
    public class Vehical
    {
        public string VehicalNumber { get; set; }
        public string Color { get; set; }
        public string VehicalType { get; set; }
        public string Model { get; set; }

       
        public Vehical()
        {
            VehicalNumber = "BAN 4046";
            Color = "Red";
            VehicalType = "Car";
            Model = "2022";
        }

    }
}
