
using System;

class TiemposEjecucion
{
    static void Main()
    {
        int cantidad = LeerCantidad("Cantidad de tiempos que desea registrar: ", 1, 200);

        double[] mediciones = new double[cantidad];

        RegistrarTiempos(mediciones);

        MostrarTiempos("TIEMPOS ORIGINALES", mediciones);

        int totalComparaciones = 0;
        int totalMovimientos = 0;

        OrdenarShell(mediciones, ref totalComparaciones, ref totalMovimientos);

        MostrarTiempos("TIEMPOS ORDENADOS DE MENOR A MAYOR", mediciones);

        Console.WriteLine("\nESTADISTICAS DEL ORDENAMIENTO");
        Console.WriteLine("Comparaciones realizadas: " + totalComparaciones);
        Console.WriteLine("Movimientos realizados: " + totalMovimientos);

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }

    // Registra las mediciones de tiempo
    static void RegistrarTiempos(double[] datos)
    {
        Console.WriteLine("\nREGISTRO DE TIEMPOS DE EJECUCION");

        for (int i = 0; i < datos.Length; i++)
        {
            double tiempo;

            Console.Write("Tiempo de ejecucion " + (i + 1) + ": ");

            while (!double.TryParse(Console.ReadLine(), out tiempo) ||
                double.IsNaN(tiempo) ||
                double.IsInfinity(tiempo) ||
                tiempo < 0)
            {
                Console.Write("Ingrese un tiempo valido mayor o igual a cero: ");
            }

            datos[i] = tiempo;
        }
    }

    // Comprueba que la cantidad ingresada sea correcta
    static int LeerCantidad(string mensaje, int minimo, int maximo)
    {
        int cantidad;

        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out cantidad) ||
            cantidad < minimo || cantidad > maximo)
        {
            Console.Write("Cantidad incorrecta. " + mensaje);
        }

        return cantidad;
    }

    // Aplica ShellSort utilizando intervalos que disminuyen
    static void OrdenarShell(double[] datos, ref int comparaciones,
        ref int movimientos)
    {
        for (int intervalo = datos.Length / 2;
            intervalo > 0; intervalo /= 2)
        {
            // Revisa los elementos separados por el intervalo actual
            for (int i = intervalo; i < datos.Length; i++)
            {
                double auxiliar = datos[i];
                int posicion = i;

                while (posicion >= intervalo)
                {
                    comparaciones++;

                    if (datos[posicion - intervalo] > auxiliar)
                    {
                        datos[posicion] = datos[posicion - intervalo];
                        movimientos++;
                        posicion -= intervalo;
                    }
                    else
                    {
                        break;
                    }
                }

                datos[posicion] = auxiliar;
                movimientos++;
            }
        }
    }

    // Presenta los tiempos registrados
    static void MostrarTiempos(string titulo, double[] datos)
    {
        Console.WriteLine("\n" + titulo);
        Console.WriteLine("--------------------------------");

        for (int i = 0; i < datos.Length; i++)
        {
            Console.WriteLine("Tiempo " + (i + 1) + ": " + datos[i]);
        }

        Console.WriteLine("--------------------------------");
    }
}
