using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPro3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n1, n2, n3, suma, resultado;

            Console.WriteLine("Número 1:");
            n1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Número 2:");
            n2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Número 3:");
            n3 = double.Parse(Console.ReadLine());

            suma = n2 + n3;
            resultado= n1 * suma;


            Console.WriteLine("El resultado es:" + resultado);
            Console.ReadLine();
        }
    }
}
