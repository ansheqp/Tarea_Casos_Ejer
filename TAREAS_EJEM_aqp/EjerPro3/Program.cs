using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerPro3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n1, n2, promedio, residuo;

            Console.WriteLine("Número 1:");
            n1= double.Parse(Console.ReadLine());

            Console.WriteLine("Número 2:");
            n2= double.Parse(Console.ReadLine());

            residuo = n1 % n2;
            promedio = (n1 + n2) / 2;

            Console.WriteLine("El residuo es:"+residuo);
            Console.WriteLine("El promedio es:"+promedio);
            Console.ReadLine();
        }
    }
}
