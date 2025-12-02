using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetectorDeIncendios
    {
        class Program
        {
            static void Main(string[] args)
            {
                int temperaturaActual, humoActual;
                char opcionContinuar;

                do
                {
                    Console.WriteLine("--- Lector de Sensores (Detector Version 3) ---");
                    Console.Write("Ingrese la temperatura actual (°C): ");
                    temperaturaActual = int.Parse(Console.ReadLine());

                    Console.Write("Ingrese el nivel de humo actual (%): ");
                    humoActual = int.Parse(Console.ReadLine());

                    EvaluarEstadoAnidado(temperaturaActual, humoActual);
                Console.WriteLine();
                Console.Write("¿Desea realizar otra lectura? (S/N): ");
                opcionContinuar = char.Parse(Console.ReadLine().ToUpper());
                Console.Clear();

            } while (opcionContinuar != 'N');

            Console.WriteLine("Saliendo del sistema. Adiós.");
        }

        static void EvaluarEstadoAnidado(int temp, int hum)
        {
            // Nivel ROJO: La condición más crítica se evalúa primero 
            if (temp >= 60 || hum >= 60)
            {
                Console.WriteLine("***************************************************");
                Console.WriteLine("!!! ALERTA ROJA - ¡EVACUACION INMEDIATA! !!!");
                Console.WriteLine("***************************************************");
            }
            else // Si no es ROJO, evaluamos si es AMARILLO 
            {
                if (temp >= 40 || hum >= 30)
                {
                    Console.WriteLine("--- ALERTA AMARILLA - Precaución, revisar área. ---");
                }
                else // Si no es ni ROJO ni AMARILLO, es VERDE 
                {
                    Console.WriteLine("--- ALERTA VERDE - Normal. ---");
                }
            }

            // Reporte detallado de la lectura 
            Console.WriteLine("Reporte de Sensores:");
            Console.WriteLine($" - Temperatura: {temp} °C");
            Console.WriteLine($" - Humo: {hum} %");
        }
    }
}
   
