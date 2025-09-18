using System;

namespace Laboratorio43
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Lab 4-3 - Promedio (do...while)";

            int suma = 0, cant = 0, valor;
            do
            {
                Console.Write("Ingrese un número (0 para finalizar): ");
                valor = int.Parse(Console.ReadLine() ?? "0");

                if (valor != 0)
                {
                    suma += valor;
                    cant++;
                }
            } while (valor != 0);

            if (cant != 0)
            {
                double promedio = (double)suma / cant;
                Console.WriteLine($"El promedio de los valores ingresados es: {promedio}");
            }
            else
            {
                Console.WriteLine("No se ingresaron valores");
            }

            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
