using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace METHODS
{
    class Program
    {
        static void Main(string[] args)
        {
            usere();
            int resalt =add(5, 6);
            String n = names("Pasan","Kalhara");
            Console.WriteLine(resalt);
            Console.WriteLine(n);
            Console.ReadKey();
        }

        static void usere() { 
        Console.WriteLine("My frist Methods ");
        
        }
        public static int add(int num1,int num2)
        {
            return num1 + num2;
        }
        public static String names(String name,String lname)
        {
           
            return "MY name is " + name +" "+ lname;
        }
    }
}
