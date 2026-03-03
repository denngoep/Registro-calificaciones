using System;

class Program
{
    static void Main()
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

        foreach (int nota in calificaciones)
        {
            suma += nota;
        }

        double promedio = (double)suma / calificaciones.Length;

        Console.WriteLine($"Suma total: {suma}");
        Console.WriteLine($"Promedio: {promedio}");

        Console.WriteLine("\n=== POSICIONES PARES ===");

        for (int i = 0; i < calificaciones.Length; i += 2)
        {
            Console.WriteLine($"Posición par: {calificaciones[i]}");
        }


        Console.WriteLine("\n=== CONTROL DE ACCESO ===");

        int intentos = 0;
        string claveCorrecta = "sena2025";
        string ingreso = "";

        while (ingreso != claveCorrecta && intentos < 3)
        {
            Console.Write("Ingresa la clave: ");
            ingreso = Console.ReadLine();
            intentos++;

            if (ingreso != claveCorrecta && intentos < 3)
            {
                Console.WriteLine($"Clave incorrecta. Intentos restantes: {3 - intentos}");
            }
        }

        if (ingreso == claveCorrecta)
        {
            Console.WriteLine("Acceso concedido.");
        }
        else
        {
            Console.WriteLine("Acceso bloqueado.");
        }


        int opcion;

        do
        {
            Console.WriteLine("\n=== MENÚ PRINCIPAL ===");
            Console.WriteLine("1. Ver promedio del grupo");
            Console.WriteLine("2. Ver calificación más alta");
            Console.WriteLine("3. Salir");
            Console.Write("Elige una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine($"Promedio del grupo: {promedio}");
                    break;

                case 2:
                    int mayor = calificaciones[0];

                    foreach (int n in calificaciones)
                    {
                        if (n > mayor)
                            mayor = n;
                    }

                    Console.WriteLine($"Calificación más alta: {mayor}");
                    break;

                case 3:
                    Console.WriteLine("Hasta luego.");
                    break;

                default:
                    Console.WriteLine("Opción no válida. Intenta de nuevo.");
                    break;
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

        foreach (int nota in calificaciones)
        {
            if (nota < 60)
                continue;

            Console.WriteLine($"Aprobado: {nota}");
            aprobados++;
        }

        Console.WriteLine($"Total aprobados: {aprobados}");

       

        Console.WriteLine("\n=== FILTRO COMBINADO ===");

        for (int i = 0; i < calificaciones.Length; i++)
        {
            int nota = calificaciones[i];

            if (nota < 70)
                continue;

            if (nota >= 95)
            {
                Console.WriteLine($"Búsqueda detenida al encontrar: {nota}");
                break;
            }

            Console.WriteLine($"Calificación procesada: {nota}");
        }
    }
}