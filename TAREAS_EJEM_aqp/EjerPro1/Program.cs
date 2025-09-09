using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerPro1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double bas, alt, area, perimetro;

            Console.WriteLine("Base: ");
            bas = double.Parse(Console.ReadLine());
            Console.WriteLine("Altura: ");
            alt = double.Parse(Console.ReadLine());

            area = bas * alt;
            perimetro = 2 * (bas + alt);

            Console.Write("Área: " + area + "\n");
            Console.Write("Perímetro: " + perimetro);
            Console.ReadLine();
        }
    }
}
