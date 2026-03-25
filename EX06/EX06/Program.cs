using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, dobro;
            Console.WriteLine("digite um número:");
            n1 = int.Parse(Console.ReadLine());
            dobro = n1 * 2;
            Console.WriteLine("dobro do seu número:" + dobro);
        }
    }
}
