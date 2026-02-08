using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Constructor_and_Overloading
{
    internal class person
    {
        private int age;

        public int Age
        {
            get { return age; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Age cannot be negative . Setting age to 0.");
                }
                else
                {
                    age = value;
                }   
            }
        }

        public person(int age)
        {
            Age = age;
        }

        public void getPersonInfo()
        {
            Console.WriteLine($"Person's age: {age}");
        }

    }
}
