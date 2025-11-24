using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S15_clase1_practicaEF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.Write("Elija opción: (1)Generar (2)Simular_juego (0)Salir ");
                //1. Generar las ventas (500, 2000) diarias L-V; mostrando al final
                // el monto y el día donde más se vendio, hasta quwe el monto mayor sea el día viernes
                //2. Simular un juego de tres en raya aleatorio (x,o) y que lo repita hasta que halla ganado.
                opcion = int.Parse(Console.ReadLine());
                Menu(opcion);
            } while (opcion != 0);
        }
        static void Menu(int opcion) 
        {
            switch (opcion)
            {
                case 1: Generar(); break;
                case 2: Simular(); break;
                case 0: Console.WriteLine("Saliendo..."); break;
                default: Console.WriteLine("Opción no válida"); break;
            }
        }
        static void Generar() 
        {
                Random num = new Random();
                string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };
                int[] ventas = new int[5];
                int maxV, diaM;
                do
                {
                    for (int i = 0; i < dias.Length; i++)
                    {
                        ventas[i] = num.Next(500, 2001);
                        Console.WriteLine($"{dias[i]}: {ventas[i]}");
                    }
                    maxV = ventas[0];
                    diaM = 0;
                    for (int i = 1; i < ventas.Length; i++)
                    {
                        if (ventas[i] > maxV)
                        {
                            maxV = ventas[i];
                            diaM = i;
                        }
                    }
                    Console.WriteLine($"Mayor venta: {maxV} en {dias[diaM]}");
                    Console.WriteLine();
                } while (diaM != 4);
        }
        static void Simular()
        {
            Random num = new Random();
            char[] sim = { 'x', 'o' };
            char[,] t = new char[3,3];
            int g = int.Parse(Console.ReadLine());
            int p = int.Parse(Console.ReadLine());
            int[,] m = new int[g, p];
            for (int i = 0; i < g; i++)
            {
                for (int j = 0; j < p; j++)
                { Console.Write("\t" + m[i, j]); }
                Console.Write("Ganador = ");
            }
        }
        static void xd() 
        {
            int[,] m; int f; int c;
            Random numm = new Random();
            for (int i = 0; i < f; i++)
            {
                for (int j = 0; j < c; j++)
                { m[i, j] = numm.Next(10); }
            }

            for (int i = 0; i < f; i++)
            {
                for (int j = 0; j < c; j++)
                { Console.Write("\t" + m[i, j]); }
                Console.WriteLine();
            }
        }
    }
}
