using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, multiplicacao;
            Console.WriteLine("digiteo primeiro número:");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("digite o segundo número:");
            n2 = int.Parse(Console.ReadLine());
            multiplicacao = n1 * n2;
            Console.WriteLine("resultado:" + multiplicacao);

        }
    }
}
