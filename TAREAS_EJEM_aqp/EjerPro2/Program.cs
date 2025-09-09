using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerPro2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double edad1, edad2, suma;

            Console.WriteLine("Ingrese la edad de José:");
            edad1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese la edad de Julia:");
            edad2 = double.Parse(Console.ReadLine());

            suma = edad1 + edad2;

            Console.WriteLine("La suma es:" + suma);
            Console.ReadLine();
        }
    }
}
