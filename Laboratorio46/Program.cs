using System;

namespace Laboratorio46
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Lab 4-6 - Constantes y Math";
            Console.Write("Digite el radio del círculo: ");
            double radio = double.Parse(Console.ReadLine() ?? "0");

            double area = Math.Pow(radio, 2) * Math.PI;

            Console.WriteLine($"El área del círculo es: {area}");
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
