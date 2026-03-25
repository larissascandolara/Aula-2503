using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX12
{
    internal class Program
    {
        static void Main(string[] args)
        {//Leia um número e informe se ele é par ou ímpar.
            int n1;
            Console.WriteLine("digite um número:");
            n1 = int.Parse(Console.ReadLine());
            if (n1 % 2== 0)
            {
                Console.WriteLine("o número digitado é par.");
            }
            else
            {
                Console.WriteLine("o número digitado é impar.");
            }
        }
    }
}
