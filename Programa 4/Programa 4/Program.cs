
using System;

class RankingDeportivo
{
    static int totalComparaciones = 0;
    static int totalIntercambios = 0;

    static void Main()
    {
        int cantidad = LeerDato("Cantidad de participantes: ", 1, 100);

        string[] participantes = new string[cantidad];
        int[] puntuaciones = new int[cantidad];

        RegistrarParticipantes(participantes, puntuaciones);

        MostrarRanking("RANKING ORIGINAL", participantes, puntuaciones);

        QuickSortDeportivo(participantes, puntuaciones, 0, cantidad - 1);

        MostrarRanking("RANKING FINAL", participantes, puntuaciones);

        Console.WriteLine("\nESTADISTICAS DEL ORDENAMIENTO");
        Console.WriteLine("Comparaciones realizadas: " + totalComparaciones);
        Console.WriteLine("Intercambios realizados: " + totalIntercambios);

        Console.WriteLine("\nPresione una tecla para finalizar...");
        Console.ReadKey();
    }

    // Registra los datos de cada participante
    static void RegistrarParticipantes(string[] nombres, int[] puntos)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            do
            {
                Console.Write("Nombre del participante " + (i + 1) + ": ");
                nombres[i] = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombres[i]))
                {
                    Console.WriteLine("Debe ingresar un nombre.");
                }

            } while (string.IsNullOrWhiteSpace(nombres[i]));

            puntos[i] = LeerDato("Puntuacion obtenida: ", 0, 1000000);
        }
    }

    // Valida que la puntuacion este dentro del rango permitido
    static int LeerDato(string mensaje, int minimo, int maximo)
    {
        int dato;

        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out dato) ||
            dato < minimo || dato > maximo)
        {
            Console.Write("Entrada incorrecta. " + mensaje);
        }

        return dato;
    }

    // Organiza el ranking de mayor a menor
    static void QuickSortDeportivo(string[] nombres, int[] puntos,
        int inicio, int final)
    {
        if (inicio < final)
        {
            int limite = SepararParticipantes(nombres, puntos, inicio, final);

            QuickSortDeportivo(nombres, puntos, inicio, limite - 1);
            QuickSortDeportivo(nombres, puntos, limite + 1, final);
        }
    }

    // Coloca primero las puntuaciones mas altas
    static int SepararParticipantes(string[] nombres, int[] puntos,
        int inicio, int final)
    {
        int pivote = puntos[final];
        int posicion = inicio - 1;

        for (int actual = inicio; actual < final; actual++)
        {
            totalComparaciones++;

            if (puntos[actual] >= pivote)
            {
                posicion++;
                IntercambiarDatos(nombres, puntos, posicion, actual);
            }
        }

        IntercambiarDatos(nombres, puntos, posicion + 1, final);

        return posicion + 1;
    }

    // Cambia de lugar al participante y su puntuacion al mismo tiempo
    static void IntercambiarDatos(string[] nombres, int[] puntos,
        int primero, int segundo)
    {
        if (primero == segundo)
        {
            return;
        }

        string nombreTemporal = nombres[primero];
        nombres[primero] = nombres[segundo];
        nombres[segundo] = nombreTemporal;

        int puntosTemporales = puntos[primero];
        puntos[primero] = puntos[segundo];
        puntos[segundo] = puntosTemporales;

        totalIntercambios++;
    }

    // Muestra la posicion y los puntos de cada participante
    static void MostrarRanking(string titulo, string[] nombres, int[] puntos)
    {
        Console.WriteLine("\n" + titulo);
        Console.WriteLine("--------------------------------");

        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine("Lugar " + (i + 1) + ": " +
                nombres[i] + " - " + puntos[i] + " puntos");
        }

        Console.WriteLine("--------------------------------");
    }
}
