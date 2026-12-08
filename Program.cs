using System;
using System.Diagnostics;

namespace Proyecto_Final
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int seed = 12345;
            int[] escenarios = { 10_000, 100_000, 1_000_000 };

            Console.WriteLine("=== SIMULACION MONTE CARLO: ENTREGAS DE 3 TRAMOS ===");
            Console.WriteLine($"Nucleos logicos disponibles: {Environment.ProcessorCount}");
            Console.WriteLine($"Semilla base: {seed}\n");

            foreach (int n in escenarios)
            {
                Stopwatch sw = Stopwatch.StartNew();
                SimStats resSeq = MotorSecuencial.Ejecutar(n, seed);
                sw.Stop(); // Detenemos el cronometro ANTES de imprimir en consola

                Console.WriteLine($"--- ESCENARIO: {n:N0} SIMULACIONES (SECUENCIAL) ---");
                Console.WriteLine($"Cantidad procesada : {resSeq.Count:N0}");
                Console.WriteLine($"Suma de segundos   : {resSeq.SumSeconds:N2} s");
                Console.WriteLine($"Minimo             : {resSeq.MinSeconds:F2} s ({resSeq.MinSeconds / 60.0:F2} min)");
                Console.WriteLine($"Maximo             : {resSeq.MaxSeconds:F2} s ({resSeq.MaxSeconds / 60.0:F2} min)");
                Console.WriteLine($"Promedio           : {resSeq.AverageSeconds:F2} s ({resSeq.AverageSeconds / 60.0:F2} min)");
                Console.WriteLine($"Entregas <= 30 min : {resSeq.UnderOrEqual30Min:N0} ({resSeq.PctUnderOrEqual30Min:F2}%)");
                Console.WriteLine($"Entregas > 45 min  : {resSeq.Over45Min:N0} ({resSeq.PctOver45Min:F2}%)");
                Console.WriteLine($"Tiempo ejecucion   : {sw.Elapsed.TotalMilliseconds:F4} ms\n");
            }

            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}