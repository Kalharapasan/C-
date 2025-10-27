using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WhileLoop2
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            int numberofattempt = 0;
            int attempt = 0;
            while (attempt!=6)
            {
                attempt = random.Next(1, 100);
                Console.WriteLine("Tome rolled :-"+attempt);
                numberofattempt++;
            }
            Console.WriteLine("I am toke Tome " + numberofattempt + "attempt of roll a six ");

            Console.ReadKey();
        }
    }
}
