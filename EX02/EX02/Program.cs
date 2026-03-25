using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, soma;
            Console.WriteLine("primeiro número:");
            n1=int.Parse(Console.ReadLine());
            Console.WriteLine("segundo número:");
            n2=int.Parse(Console.ReadLine() );
            soma = n1 + n2;
            Console.WriteLine("resultado:" + soma);

        }
    }
}
