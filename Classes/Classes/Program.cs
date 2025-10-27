using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Classes
{
    class frind
    {
        public String name = "Kalhara";
        public int age = 22;
        public float happynes = 10.55f;

        public void print() {
            Console.WriteLine("My name is "+name);
            Console.WriteLine("My age is " + age);
            Console.WriteLine("Happynes is " +happynes);
        
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            frind ob = new frind();
            ob.print();

            Console.ReadKey();
        }
    }
}
