using System;

namespace Laboratorio42
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Lab 4-2 - Factorial (for)";
            Console.Write("Ingrese un número entero: ");
            int n = int.Parse(Console.ReadLine() ?? "0");

            long fac = 1;
            for (int i = 1; i <= n; i++)
            {
                fac *= i;
            }

            Console.WriteLine($"La factorial es: {fac}");
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
