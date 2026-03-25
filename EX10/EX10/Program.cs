using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX10
{
    internal class Program
    {
        static void Main(string[] args)
        {//Leia a idade de uma pessoa e mostre quantos anos ela terá daqui a 10 anos.
            int idade, dezmais;
            Console.WriteLine("digite sua idade:");
            idade=int.Parse(Console.ReadLine());
            dezmais = idade + 10;
            Console.WriteLine("\nsua idade daqui 10 anos:"+dezmais);


        }
    }
}
