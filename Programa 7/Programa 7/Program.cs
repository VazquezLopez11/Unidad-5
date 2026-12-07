
using System;

class OrdenamientoIdentificadores
{
    static void Main()
    {
        int cantidad = LeerCantidad(
            "Cantidad de identificadores: ", 1, 500);

        int[] numeros = new int[cantidad];

        RegistrarIdentificadores(numeros);

        MostrarNumeros("IDENTIFICADORES ORIGINALES", numeros);

        int totalPasadas = 0;
        int totalMovimientos = 0;

        OrdenarRadix(numeros, ref totalPasadas, ref totalMovimientos);

        MostrarNumeros("IDENTIFICADORES ORDENADOS", numeros);

        Console.WriteLine("\nESTADISTICAS DEL ORDENAMIENTO");
        Console.WriteLine("Pasadas realizadas: " + totalPasadas);
        Console.WriteLine("Movimientos realizados: " + totalMovimientos);

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }

    // Registra los numeros de identificacion
    static void RegistrarIdentificadores(int[] datos)
    {
        Console.WriteLine("\nREGISTRO DE IDENTIFICADORES");

        for (int i = 0; i < datos.Length; i++)
        {
            datos[i] = LeerNumero(
                "Identificador " + (i + 1) + ": ", 0, int.MaxValue);
        }
    }

    // Valida que la cantidad ingresada sea correcta
    static int LeerCantidad(string mensaje, int minimo, int maximo)
    {
        int cantidad;

        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out cantidad) ||
            cantidad < minimo || cantidad > maximo)
        {
            Console.Write("Dato incorrecto. " + mensaje);
        }

        return cantidad;
    }

    // Valida que los identificadores sean numeros no negativos
    static int LeerNumero(string mensaje, int minimo, int maximo)
    {
        int numero;

        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out numero) ||
            numero < minimo || numero > maximo)
        {
            Console.Write("Identificador incorrecto. " + mensaje);
        }

        return numero;
    }

    // Ordena los numeros mediante Radix Sort
    static void OrdenarRadix(int[] datos, ref int pasadas,
        ref int movimientos)
    {
        if (datos.Length == 0)
            return;

        int mayor = datos[0];

        // Busca el numero mayor para conocer sus digitos
        for (int i = 1; i < datos.Length; i++)
        {
            if (datos[i] > mayor)
                mayor = datos[i];
        }

        int[] auxiliar = new int[datos.Length];

        // Comienza por unidades, despues decenas, centenas, etc.
        for (long posicion = 1; mayor / posicion > 0; posicion *= 10)
        {
            pasadas++;

            int[] conteo = new int[10];

            // Cuenta cuantas veces aparece cada digito
            for (int i = 0; i < datos.Length; i++)
            {
                int digito = (int)((datos[i] / posicion) % 10);
                conteo[digito]++;
            }

            // Acumula las posiciones para distribuir los numeros
            for (int i = 1; i < 10; i++)
            {
                conteo[i] += conteo[i - 1];
            }

            // Acomoda los numeros en el arreglo auxiliar
            for (int i = datos.Length - 1; i >= 0; i--)
            {
                int digito = (int)((datos[i] / posicion) % 10);

                auxiliar[--conteo[digito]] = datos[i];
                movimientos++;
            }

            // Copia los resultados al arreglo original
            for (int i = 0; i < datos.Length; i++)
            {
                datos[i] = auxiliar[i];
                movimientos++;
            }

            // Evita que el valor de la posicion se desborde
            if (posicion > long.MaxValue / 10)
                break;
        }
    }

    // Muestra los identificadores en pantalla
    static void MostrarNumeros(string titulo, int[] datos)
    {
        Console.WriteLine("\n" + titulo);
        Console.WriteLine("--------------------------------");

        for (int i = 0; i < datos.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + datos[i]);
        }

        Console.WriteLine("--------------------------------");
    }
}
