using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPro4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double numero, unidad, decena;

            Console.Write("Ingrese un numero 2 cifras:");
            numero = double.Parse(Console.ReadLine());

            unidad = (int)numero % 10;
            decena = (int)numero / 10 % 10;

            Console.WriteLine("La unidad es:" + unidad);
            Console.WriteLine("la decena es:" + decena);
            Console.ReadLine();
        }
    }
}
