using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, divisao;
            Console.WriteLine("digite o primeiro número:");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("digite o segundo número:");
            n2=int.Parse(Console.ReadLine());
            divisao = n1 / n2;
            Console.WriteLine("resuktado:" + divisao);
        }
    }
}
