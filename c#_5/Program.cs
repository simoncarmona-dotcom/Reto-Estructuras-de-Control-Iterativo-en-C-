using System;

namespace RetoEstructurasIterativas
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] calificaciones = { 72, 85, 91, 60, 43, 78, 95, 55, 88, 67 };

            Console.WriteLine("=== REGISTRO DE CALIFICACIONES ===");
            for (int i = 0; i < calificaciones.Length; i++)
            {
                Console.WriteLine($"Estudiante {i + 1}: {calificaciones[i]}");
            }

            Console.WriteLine("\n=== ORDEN DESCENDENTE ===");
            for (int i = calificaciones.Length - 1; i >= 0; i--)
            {
                Console.WriteLine($"Estudiante {i + 1}: {calificaciones[i]}");
            }

            Console.WriteLine("\n=== PROMEDIO DEL GRUPO ===");
            int suma = 0;
            foreach (int cal in calificaciones)
            {
                suma += cal;
            }
            double promedio = (double)suma / calificaciones.Length;
            Console.WriteLine($"Suma total: {suma}");
            Console.WriteLine($"Promedio: {promedio:F1}");

            Console.WriteLine("\n=== POSICIONES PARES ===");
            for (int i = 0; i < calificaciones.Length; i += 2)
            {
                Console.WriteLine($"Posición par: {calificaciones[i]}");
            }

            Console.WriteLine("\n=== CONTROL DE ACCESO ===");
            int intentos = 0;
            string clave = "sena2025";
            bool accesoConcedido = false;

            while (intentos < 3 && !accesoConcedido)
            {
                Console.Write("Ingresa la clave: ");
                string intentoUsuario = Console.ReadLine();

                if (intentoUsuario == clave)
                {
                    Console.WriteLine("Acceso concedido.");
                    accesoConcedido = true;
                }
                else
                {
                    intentos++;
                    if (intentos < 3)
                    {
                        Console.WriteLine($"Clave incorrecta. Intentos restantes: {3 - intentos}");
                    }
                    else
                    {
                        Console.WriteLine("Acceso bloqueado.");
                    }
                }
            }

            Console.WriteLine("\n=== MENÚ PRINCIPAL ===");
            int opcion;
            do
            {
                Console.WriteLine("1. Ver promedio del grupo");
                Console.WriteLine("2. Ver calificación más alta");
                Console.WriteLine("3. Salir");
                Console.Write("Elige una opción: ");
                
                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    if (opcion == 1)
                    {
                        Console.WriteLine($"Promedio del grupo: {promedio:F1}\n");
                    }
                    else if (opcion == 2)
                    {
                        int max = calificaciones[0];
                        foreach (int c in calificaciones) { if (c > max) max = c; }
                        Console.WriteLine($"Calificación más alta: {max}\n");
                    }
                    else if (opcion == 3)
                    {
                        Console.WriteLine("Hasta luego.");
                    }
                    else
                    {
                        Console.WriteLine("Opción no válida. Intenta de nuevo.\n");
                    }
                }
                else
                {
                    Console.WriteLine("Opción no válida. Intenta de nuevo.\n");
                }
            } while (opcion != 3);

            Console.WriteLine("\n=== PRIMERA CALIFICACIÓN REPROBATORIA ===");
            for (int i = 0; i < calificaciones.Length; i++)
            {
                if (calificaciones[i] < 60)
                {
                    Console.WriteLine($"Encontrada en posición {i + 1}: {calificaciones[i]}");
                    break;
                }
            }

            Console.WriteLine("\n=== ESTUDIANTES APROBADOS ===");
            int aprobados = 0;
            foreach (int cal in calificaciones)
            {
                if (cal < 60) continue; 
                
                Console.WriteLine($"Aprobado: {cal}");
                aprobados++;
            }
            Console.WriteLine($"Total aprobados: {aprobados}");

            Console.WriteLine("\n=== FILTRO COMBINADO ===");
            for (int i = 0; i < calificaciones.Length; i++)
            {
                if (calificaciones[i] < 70) continue; 
                
                if (calificaciones[i] >= 91) 
                {
                    Console.WriteLine($"Búsqueda detenida al encontrar: {calificaciones[i]}");
                    break; 
                }
                
                Console.WriteLine($"Calificación procesada: {calificaciones[i]}");
            }
        }
    }
}