using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Array1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] number =new int[5];
            number[0] = 0;
            number[1] = 1;
            number[2] = 2;
            number[3] = 3;
            number[4] = 4;

            for (int i = 0; i < 5; i++) {
                Console.WriteLine("Array int Value is:-"+number[i]);
            
            }

            String[] name = new String[2]{
                "Kalhara","Pasan"
            };
            for (int i = 0; i <2; i++)
            {
                Console.WriteLine("Array String Value is:-" + name[i]);

            }
            Console.ReadKey();

        }
    }
}
