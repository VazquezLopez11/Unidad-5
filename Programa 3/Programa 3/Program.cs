
using System;

class Programa
{
    static int totalComparaciones = 0;
    static int totalIntercambios = 0;
    static int llamadasRecursivas = 0;

    static void Main()
    {
        int[] datos = new int[20];

        CapturarNumeros(datos);

        MostrarNumeros("Numeros originales", datos);

        OrdenarQuickSort(datos, 0, datos.Length - 1);

        MostrarNumeros("Numeros ordenados", datos);

        Console.WriteLine("\nComparaciones realizadas: " + totalComparaciones);
        Console.WriteLine("Intercambios realizados: " + totalIntercambios);
        Console.WriteLine("Llamadas recursivas: " + llamadasRecursivas);

        Console.ReadKey();
    }

    // Solicita los 20 numeros al usuario
    static void CapturarNumeros(int[] numeros)
    {
        for (int i = 0; i < numeros.Length; i++)
        {
            numeros[i] = LeerNumero("Ingrese el numero " + (i + 1) + ": ");
        }
    }

    // Comprueba que el dato ingresado sea un numero entero
    static int LeerNumero(string mensaje)
    {
        int numero;

        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out numero))
        {
            Console.Write("Dato incorrecto. Ingrese un numero entero: ");
        }

        return numero;
    }

    // Metodo principal de ordenamiento QuickSort
    static void OrdenarQuickSort(int[] numeros, int inicio, int final)
    {
        llamadasRecursivas++;

        if (inicio < final)
        {
            int posicionPivote = Dividir(numeros, inicio, final);

            OrdenarQuickSort(numeros, inicio, posicionPivote - 1);
            OrdenarQuickSort(numeros, posicionPivote + 1, final);
        }
    }

    // Separa los numeros tomando el ultimo elemento como pivote
    static int Dividir(int[] numeros, int inicio, int final)
    {
        int pivote = numeros[final];
        int posicion = inicio - 1;

        for (int j = inicio; j < final; j++)
        {
            totalComparaciones++;

            if (numeros[j] <= pivote)
            {
                posicion++;
                CambiarPosicion(numeros, posicion, j);
            }
        }

        CambiarPosicion(numeros, posicion + 1, final);

        return posicion + 1;
    }

    // Intercambia los valores de dos posiciones
    static void CambiarPosicion(int[] numeros, int a, int b)
    {
        if (a == b)
            return;

        int temporal = numeros[a];
        numeros[a] = numeros[b];
        numeros[b] = temporal;

        totalIntercambios++;
    }

    // Imprime los numeros en pantalla
    static void MostrarNumeros(string titulo, int[] numeros)
    {
        Console.WriteLine("\n" + titulo + ": " +
            string.Join(", ", numeros));
    }
}
