using System;

namespace Laboratorio45
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Lab 4-5 - Multi-inicialización de variables";

            // Declaración
            int edad1, edad2, edad3, edad4;
            int edad5 = 31;

            // Multi-inicialización
            edad1 = edad2 = edad3 = edad4 = 32;

            Console.WriteLine("({0}, {1}, {2}, {3}, {4})", edad1, edad2, edad3, edad4, edad5);
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
