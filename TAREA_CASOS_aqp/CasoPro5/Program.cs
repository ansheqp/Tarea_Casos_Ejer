using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPro5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double numero, unidad, decena, centena;

            Console.Write("Ingrese un numero (3 cifras):");
            numero = double.Parse(Console.ReadLine());

            unidad = (int)numero % 10;   //(int)numero convierte el double a int,sin decimales
            decena = (int)numero / 10 % 10;
            centena= (int)numero / 100 % 10;

            Console.WriteLine("La unidad es:" + unidad);
            Console.WriteLine("la decena es:" + decena);
            Console.WriteLine("la centena es:" + centena);
            Console.ReadLine();
        }
    }
}
