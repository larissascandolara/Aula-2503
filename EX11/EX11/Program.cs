using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;

namespace EX11
{
    internal class Program
    {
        static void Main(string[] args)
        {//Leia um número e informe se ele é positivo ou negativo.
            double numero;
            Console.WriteLine("Digte seu número:");
            numero = double.Parse(Console.ReadLine());
            if (numero > 0)
            {
                Console.WriteLine("seu número é positivo.");
                    
                   }

            else if (0 > numero) 
    
            { 
                  Console.WriteLine("seu número é negativo.");
            }
           
            else

            {

                 Console.WriteLine("seu numero é igual a zero.");
               }
                   
            




        }
    }
}
