using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n1;
            Console.WriteLine("Digite um número: ");
            n1=double.Parse(Console.ReadLine());
            if (n1 > 100)
            {
                Console.WriteLine("o número digitado é maior que 100.");

            }
            else if (100>n1)
            {
                Console.WriteLine("o número digitado é menor que 100.");

            }
            else 
                {
                Console.WriteLine("o número digitado é igual a 100.");
            }
         
        }
    }
}
