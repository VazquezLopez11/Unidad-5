
using System;

class Programa
{
    static void Main()
    {
        int cantidad = LeerEntero("Cantidad de alumnos: ", 1, 100);

        string[] alumnos = new string[cantidad];
        double[] calificaciones = new double[cantidad];

        CapturarDatos(alumnos, calificaciones);

        MostrarDatos("Calificaciones originales", alumnos, calificaciones);

        Console.WriteLine("\n1. Ordenar de menor a mayor");
        Console.WriteLine("2. Ordenar de mayor a menor");

        int opcion = LeerEntero("Elija una opcion: ", 1, 2);

        int comparaciones = 0;
        int cambios = 0;

        OrdenarBurbuja(alumnos, calificaciones, opcion,
            ref comparaciones, ref cambios);

        MostrarDatos("Calificaciones ordenadas", alumnos, calificaciones);

        Console.WriteLine("\nTotal de comparaciones: " + comparaciones);
        Console.WriteLine("Total de intercambios: " + cambios);

        Console.ReadKey();
    }

    // Registra los datos de cada estudiante
    static void CapturarDatos(string[] alumnos, double[] calificaciones)
    {
        for (int i = 0; i < alumnos.Length; i++)
        {
            do
            {
                Console.Write("Nombre del alumno " + (i + 1) + ": ");
                alumnos[i] = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(alumnos[i]))
                    Console.WriteLine("Debe ingresar un nombre.");

            } while (string.IsNullOrWhiteSpace(alumnos[i]));

            calificaciones[i] = LeerDouble(
                "Calificacion (0 a 100): ", 0, 100);
        }
    }

    // Aplica el metodo de ordenamiento Burbuja
    static void OrdenarBurbuja(string[] alumnos, double[] calificaciones,
        int opcion, ref int comparaciones, ref int cambios)
    {
        for (int i = 0; i < calificaciones.Length - 1; i++)
        {
            bool huboCambio = false;

            for (int j = 0; j < calificaciones.Length - 1 - i; j++)
            {
                comparaciones++;

                bool intercambiar = opcion == 1
                    ? calificaciones[j] > calificaciones[j + 1]
                    : calificaciones[j] < calificaciones[j + 1];

                if (intercambiar)
                {
                    double temporal = calificaciones[j];
                    calificaciones[j] = calificaciones[j + 1];
                    calificaciones[j + 1] = temporal;

                    string nombreTemporal = alumnos[j];
                    alumnos[j] = alumnos[j + 1];
                    alumnos[j + 1] = nombreTemporal;

                    cambios++;
                    huboCambio = true;
                }
            }

            if (!huboCambio)
                break;
        }
    }

    // Solicita un numero entero dentro del rango indicado
    static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        int numero;
        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out numero) ||
            numero < minimo || numero > maximo)
        {
            Console.Write("Dato incorrecto. " + mensaje);
        }

        return numero;
    }

    // Comprueba que la calificacion sea valida
    static double LeerDouble(string mensaje, double minimo, double maximo)
    {
        double numero;
        Console.Write(mensaje);

        while (!double.TryParse(Console.ReadLine(), out numero) ||
            double.IsNaN(numero) || double.IsInfinity(numero) ||
            numero < minimo || numero > maximo)
        {
            Console.Write("Calificacion no valida. " + mensaje);
        }

        return numero;
    }

    // Imprime los nombres junto con sus calificaciones
    static void MostrarDatos(string titulo, string[] alumnos,
        double[] calificaciones)
    {
        Console.WriteLine("\n" + titulo);

        for (int i = 0; i < alumnos.Length; i++)
        {
            Console.WriteLine(alumnos[i] + " - " + calificaciones[i]);
        }
    }
}
