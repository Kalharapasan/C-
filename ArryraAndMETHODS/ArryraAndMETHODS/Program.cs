using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ArryraAndMETHODS
{
    class Program
    {
        static void Main(string[] args)
        {
            arrayeg();

            Console.ReadKey();
        }

        public static void arrayeg()
        {
            int with = 10;
            int hight = 10;

            
            int[,] grid = new int[with,hight];
             //grid[2,3] = 3;


            for (int i = 0; i < with; i++)
            {
                for (int x = 0; x < hight; x++)
                {
                    Console.Write(grid[i,x]+" ");

                }
                Console.WriteLine("");

            }


        }

    }
}
