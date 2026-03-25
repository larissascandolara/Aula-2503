using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;//criar variável
            Console.WriteLine("digite um numero:");//insere texto
            numero=int.Parse(Console.ReadLine());//armazena numero
            Console.WriteLine("o número diitado foi:" + numero);//inserir texto + variavel

        }
    }
}
