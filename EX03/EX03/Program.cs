using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, subtracao;
            Console.WriteLine("digite o primeiro número:");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("digite o segundo número:");
            n2 = int.Parse(Console.ReadLine());
            subtracao = n1 - n2;
            Console.WriteLine("resultado:" + subtracao);
        }
    }
}
