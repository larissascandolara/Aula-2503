using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX08
{
    internal class Program
    {
        static void Main(string[] args)
        { //Leia um número e mostre seu antecessor e sucessor.
            int n1, ant, suc;
            Console.WriteLine("digite no primeiro número:");
            n1=int.Parse(Console.ReadLine());
            ant = n1 - 1;
            suc = n1 + 1;
            Console.WriteLine("antecessor:" + ant);
            Console.WriteLine("\nsucessor:" + suc);

        }
    }
}
