using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPro6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double radio,area,diametro;

            Console.WriteLine("Ingresa el radio del círculo: ");
            radio = double.Parse(Console.ReadLine());

            area = 3.14 * Math.Pow(radio,2); 
            diametro = 2 * radio;

            Console.WriteLine("Área del círculo: " + area);
            Console.WriteLine("Diámetro del círculo: " + diametro);

            Console.ReadLine();
        }
    }
}
