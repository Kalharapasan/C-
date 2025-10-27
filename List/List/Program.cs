using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace List
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> number =new List<int>();
            number.Add(10);
            number.Add(2);
            number.Add(5);
            number.Add(8);
            number.Add(7);
            number.Add(1);

            for (int i = 0; i <= 5;i++ )
            {
                Console.WriteLine(number[i]);

            }
            Console.ReadKey();

        }
    }
}
