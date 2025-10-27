using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IF_STATEMENTS
{
    class Program
    {
        static void Main(string[] args)
        {
            int mark =85;
            
            if(mark >=75){
                Console.WriteLine("A");
                Console.ReadKey();

            }else if (mark >=65){
                Console.WriteLine("B");
                Console.ReadKey();
        
        
            }else if (mark >=55){
                Console.WriteLine("C");
                Console.ReadKey();


            }
            else if (mark >= 35)
            {
                Console.WriteLine("S");
                Console.ReadKey();

            }
            else {
                Console.WriteLine("F");
                Console.ReadKey();
            
            }

        }

    }
}
