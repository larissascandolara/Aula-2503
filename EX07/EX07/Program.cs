using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Leia um número e mostre o triplo dele.
            int n1, triplo;
            Console.WriteLine("digite um número:");
            n1 = int.Parse(Console.ReadLine());
            triplo = n1 * 3;
            Console.WriteLine("o triplo do seu número é:" + triplo);
             
        }
    }
}
