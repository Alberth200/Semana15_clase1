using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace S15_Clase1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            Console.Write("Filas = ");
            int f = int.Parse(Console.ReadLine());
            Console.Write("Columnas = ");
            int c = int.Parse(Console.ReadLine());
            int[,]m=new int[f,c];
            do
            { //genera matriz trNSPUESTA SI ES 2 X 6 QUE SEa 6x2
                Console.Write("(1)Generar (2)Imprimir (3)Contar (4)Transpuesta (0)Salir: ");
                opcion = int.Parse(Console.ReadLine());
                Menu(opcion, m,f,c);
            }while (opcion != 0);
        }
        static void Menu(int opcion, int[,]m,int f,int c) 
        { 
            switch(opcion)
            { case 1: Generar(m,f,c); break;
                case 2: Imprimir(m, f, c); break;
                case 3: Contar(m, f, c); break;
                case 4: Transpuesta(m, f, c); break;
                case 0: Console.WriteLine("Saliendo..."); break;
                default: Console.WriteLine("Opción no válida"); break;
            }
        }
        static void Generar(int[,] m, int f, int c) 
        {
             Random numm = new Random();     
            for (int i = 0; i < f; i++)
            {
                for (int j = 0; j < c; j++)
                { m[i,j] = numm.Next(10); }
            }
        }
        static void Imprimir(int[,] m, int f, int c) 
        {
            for (int i = 0; i < f; i++)
            {
                for (int j = 0; j < c; j++)
                { Console.Write("\t" + m[i,j]); }
                Console.WriteLine();
            }
        }
        static void Contar(int[,] m, int f, int c) 
        {
            int total = 0;
                for (int i = 0; i < f; i++)
                 {int cont = 0;
                   for (int j = 0; j < c; j++)
                   {
                        {
                        if (m[i, j] % 2 == 0)
                        { cont++; total++; }}
                         Console.WriteLine(i + ": " + cont + " pares"); }
                   
                 }  Console.WriteLine("Total pares=" + total);
        }
        static void Transpuesta(int[,] m, int f, int c)
        {
                int[,] t = new int[c, f];
                for (int i = 0; i < f; i++)
                {
                    for (int j = 0; j < c; j++)
                    {
                        t[j, i] = m[i, j];
                    }
                }
                Console.WriteLine("Transpuesta:");
                for (int i = 0; i < c; i++)
                {
                    for (int j = 0; j < f; j++)
                    {
                        Console.Write("\t" + t[i, j]);
                    }
                    Console.WriteLine();
                }
        }
    }
}
