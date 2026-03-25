using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX09
{
    internal class Program
    {
        static void Main(string[] args)
        {//Leia três números e mostre a média.
            int n1, n2, n3, media;
            Console.WriteLine("primeiro número:");
            n1=int.Parse(Console.ReadLine());
            Console.WriteLine("segundo número:");
            n2 = int.Parse(Console.ReadLine());
            Console.WriteLine("terceiro número:");
            n3 = int.Parse(Console.ReadLine());
            media = (n1 + n2 + n3 ) /3;
            Console.WriteLine("resultado:" + media);

        }
    }
}
