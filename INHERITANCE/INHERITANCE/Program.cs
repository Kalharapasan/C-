using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace INHERITANCE
{
    class frind
    {
        public static int counnt = 0;

        //class variabel
        public String name = "Kalhara";
        public int age = 22;
        public float happynes = 10.55f;


        //class constructors
        public frind()
        {

            name = "avishka";
            age = 17;
            happynes = 10.55f;

            counnt++;
        }

    class Program
    {
        static void Main(string[] args)
        {
            Console.ReadKey();
        }
    }
}
