using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DoWhileLoop
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            int numberofattempt = 0;
            int attempt = 0;
            do {
                {
                    attempt = random.Next(2, 10);
                    Console.WriteLine("Tome rolled :-" + attempt);
                    numberofattempt++;
                }
            }
            while (attempt != 6);
            
            Console.WriteLine("I am toke Tome " + numberofattempt + "attempt of roll a six ");

            Console.ReadKey();
        }
    }
}
