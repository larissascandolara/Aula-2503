using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n1, n2;
            Console.WriteLine("digite um número:");
            n1=int.Parse(Console.ReadLine());
            Console.WriteLine("digite outro número:");
            n2=int.Parse(Console.ReadLine());
            if(n1>n2)
            {
                Console.WriteLine("o maior número é:"+n1);
            }
            else if (n2>n1)
            {
                Console.WriteLine("o número maior é:" + n2);
            }


        }
    }
}
