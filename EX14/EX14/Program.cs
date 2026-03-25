using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX14
{
    internal class Program
    {
        static void Main(string[] args)
        { //Leia três números e mostre o maior deles.
            int n1, n2, n3;
            Console.WriteLine("digite o primeiro número:");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("digite o segundo número:");
            n2 = int.Parse(Console.ReadLine());
            Console.WriteLine("digite o terceiro número:");
            n3 = int.Parse(Console.ReadLine());
            if (n1 > n2 && n1 > n3)
            {
                Console.WriteLine("o maior número é:" + n1);

            }
            else if (n2 > n1 && n2 > n3)
            {
                Console.WriteLine("o maior número é:" + n2);

            }
            else if (n3 > n1 && n3 > n2) 
            {
                Console.WriteLine("o maior número é:" + n3);
            }
           
        }
    }
}
