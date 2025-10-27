using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForLoop2
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 10; i++)
            {
                for (int x = 0; x <= i; x++)
                {
                    Console.Write("*");
                }
                Console.WriteLine("");
            }

            for (int m =0; m <9; m++)
            {
                for (int y=9; y>m; y--)
                {
                    Console.Write("*");
                }
                Console.WriteLine("");
            }
            Console.ReadKey();
        }
    }
}
