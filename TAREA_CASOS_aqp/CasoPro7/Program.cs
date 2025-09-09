using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPro7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int importe, billete100, billete50, billete20, billete10, moneda5, moneda2, moneda1;
            
            Console.Write("Importe monetario: ");
            importe = int.Parse(Console.ReadLine()); //Convierte ese texto en un número entero (int)

            billete100 = importe / 100;
            importe = importe % 100;

            billete50 = importe / 50;
            importe = importe % 50;

            billete20 = importe / 20;
            importe = importe % 20;

            billete10 = importe / 10;
            importe = importe % 10;

            moneda5 = importe / 5;
            importe = importe % 5;

            moneda2 = importe / 2;
            importe = importe % 2;

            moneda1 = importe / 1;

            Console.WriteLine("Cantidad de billetes de 100: " + billete100);
            Console.WriteLine("Cantidad de billetes de 50: " + billete50);
            Console.WriteLine("Cantidad de billetes de 20: " + billete20);
            Console.WriteLine("Cantidad de billetes de 10: " + billete10);
            Console.WriteLine("Cantidad de monedas de 5: " + moneda5);
            Console.WriteLine("Cantidad de monedas de 2: " + moneda2);
            Console.WriteLine("Cantidad de monedas de 1: " + moneda1);
            Console.ReadLine();
        }
    }
}
