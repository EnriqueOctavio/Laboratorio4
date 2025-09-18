using System;

namespace Laboratorio44
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Lab 4-4 - Condicional de nota";
            Console.Write("Ingrese la nota del estudiante: ");
            float score = float.Parse(Console.ReadLine() ?? "0");

            if (score >= 70)
            {
                Console.WriteLine($"Su nota es {score}. ¡Ha aprobado!");
            }
            else
            {
                Console.WriteLine($"Su nota es {score}. Ha reprobado, debe repetir.");
            }

            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
