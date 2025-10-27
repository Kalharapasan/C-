using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace class2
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


        public frind(String _name, int _age, float _happynes)
        {
            name = _name;
            age = _age;
            happynes = _happynes;

            counnt++;

        }


        //class metheds
        public void print()
        {
            Console.WriteLine("My name is " + name);
            Console.WriteLine("My age is " + age);
            Console.WriteLine("Happynes is " + happynes);

        }
        class Program
        {
            static void Main(string[] args)
            {
                frind ob = new frind();
                ob.print();

                Console.WriteLine("");

                frind ob2 = new frind("Mr.Beans", 10, 10.5f);
                ob2.print();

                Console.WriteLine("");
                Console.WriteLine("Num of Frind" + frind.counnt);

                Console.ReadKey();
            }
        }
    }
}