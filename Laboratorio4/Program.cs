using System;

namespace Laboratorio41
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Lab 4-1 - Contar hasta n (while)";
            Console.Write("Ingrese el valor de n: ");
            int n = int.Parse(Console.ReadLine() ?? "0");

            int x = 1;
            while (x <= n)
            {
                Console.Write(x);
                Console.Write(" ");
                x = x + 1;
            }

            Console.WriteLine("\nFin. Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
