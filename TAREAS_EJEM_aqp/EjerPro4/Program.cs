using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerPro4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n1, n2, suma, resta, multi, divi;

            Console.WriteLine("Número 1:");
            n1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Número 2:");
            n2 = double.Parse(Console.ReadLine());

            suma = n1 + n2;
            resta = n1 - n2;
            multi = n1 * n2;
            divi = n1 / n2;

            Console.WriteLine("El suma es:" + suma);
            Console.WriteLine("La resta es:" + resta);
            Console.WriteLine("La multiplicación es:" + multi);
            Console.WriteLine("La división es:"+ divi);
            Console.ReadLine();
        }
    }
}
