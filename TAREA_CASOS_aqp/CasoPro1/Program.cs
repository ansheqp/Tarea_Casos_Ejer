using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPro1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n1, n2, producto, división, resultado;

            Console.WriteLine("Número 1:");
            n1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Número 2:");
            n2 = double.Parse(Console.ReadLine());

            producto = n1 * n2;
            división = n1/ n2;
            resultado = producto - división;

            Console.WriteLine("El producto es:" + producto);
            Console.WriteLine("La división es:" + división);
            Console.WriteLine("La resta de ambos resultados es:" + resultado);
            Console.ReadLine();
        }
    }
}
