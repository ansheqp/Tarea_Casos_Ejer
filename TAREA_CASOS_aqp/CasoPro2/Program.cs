using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPro2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n1, n2, n3, resultado;

            Console.WriteLine("Número 1:");
            n1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Número 2:");
            n2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Número 3:");
            n3 = double.Parse(Console.ReadLine());

            resultado = (Math.Pow(n1, 2) + n2) / n3;

            Console.WriteLine("El resultado es:" + resultado);
            Console.ReadLine();
        }
    }
}
