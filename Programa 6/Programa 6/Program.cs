
using System;

class OrganizacionMatriculas
{
    static void Main()
    {
        bool continuar = true;

        while (continuar)
        {
            int cantidad = LeerCantidad(
                "Cantidad de matriculas (minimo 15): ", 15, 500);

            int[] numerosMatricula = new int[cantidad];

            RegistrarMatriculas(numerosMatricula);

            MostrarMatriculas("MATRICULAS ORIGINALES", numerosMatricula);

            int totalComparaciones = 0;
            int totalMovimientos = 0;

            OrdenarShell(numerosMatricula,
                ref totalComparaciones, ref totalMovimientos);

            MostrarMatriculas("MATRICULAS ORDENADAS", numerosMatricula);

            Console.WriteLine("\nESTADISTICAS DEL ORDENAMIENTO");
            Console.WriteLine("Comparaciones: " + totalComparaciones);
            Console.WriteLine("Movimientos: " + totalMovimientos);

            continuar = LeerRespuesta(
                "\n¿Desea ordenar otra secuencia? (S/N): ");
        }

        Console.WriteLine("\nPrograma finalizado.");
        Console.ReadKey();
    }

    // Registra las matriculas ingresadas por el usuario
    static void RegistrarMatriculas(int[] datos)
    {
        Console.WriteLine("\nREGISTRO DE MATRICULAS");

        for (int i = 0; i < datos.Length; i++)
        {
            datos[i] = LeerNumero(
                "Matricula " + (i + 1) + ": ", 0, int.MaxValue);
        }
    }

    // Valida que se ingrese una cantidad correcta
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

    // Lee y valida cada numero de matricula
    static int LeerNumero(string mensaje, int minimo, int maximo)
    {
        int numero;

        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out numero) ||
            numero < minimo || numero > maximo)
        {
            Console.Write("Matricula incorrecta. " + mensaje);
        }

        return numero;
    }

    // Comprueba si el usuario desea repetir el proceso
    static bool LeerRespuesta(string mensaje)
    {
        Console.Write(mensaje);

        string respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();

        while (respuesta != "S" && respuesta != "N")
        {
            Console.Write("Escriba solamente S o N: ");
            respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();
        }

        return respuesta == "S";
    }

    // Ordena las matriculas mediante ShellSort
    static void OrdenarShell(int[] datos, ref int comparaciones,
        ref int movimientos)
    {
        for (int intervalo = datos.Length / 2;
            intervalo > 0; intervalo /= 2)
        {
            for (int i = intervalo; i < datos.Length; i++)
            {
                int auxiliar = datos[i];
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

    // Muestra las matriculas en pantalla
    static void MostrarMatriculas(string titulo, int[] datos)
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
