using System;

namespace Laboratorio47
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Lab 4-7 - Parámetros opcionales";

            int numeroUno = 70;
            double numeroDos = 67.89;
            double numeroTres = 67.89;

            Console.WriteLine(Suma(numeroUno, numeroDos));
            Console.WriteLine(Suma(numeroUno, numeroDos, numeroTres));

            // Compare y analice las salidas de las 2 sumas
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }

        // z es opcional (tiene valor por defecto 0)
        static double Suma(int x, double y, double z = 0)
        {
            return x + y + z;
        }
    }
}
