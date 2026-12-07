
using System;

class OrdenamientoVentas
{
    // Estructura que almacena los datos de cada venta
    struct RegistroVenta
    {
        public int Folio;
        public string Producto;
        public int Cantidad;
    }

    static void Main()
    {
        RegistroVenta[] registros = new RegistroVenta[10];

        CrearVentas(registros);

        MostrarVentas("VENTAS ORIGINALES", registros);

        int totalPasadas = 0;
        int totalMovimientos = 0;

        OrdenarPorFolio(registros, ref totalPasadas, ref totalMovimientos);

        MostrarVentas("VENTAS ORDENADAS POR FOLIO", registros);

        Console.WriteLine("\nESTADISTICAS DEL ORDENAMIENTO");
        Console.WriteLine("Pasadas realizadas: " + totalPasadas);
        Console.WriteLine("Movimientos realizados: " + totalMovimientos);

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }

    // Genera los registros de las ventas
    static void CrearVentas(RegistroVenta[] datos)
    {
        string[] nombresProductos =
        {
            "Teclado", "Mouse", "Monitor", "Cable", "Memoria",
            "Bocina", "Camara", "USB", "Audifonos", "Cargador"
        };

        Random aleatorio = new Random();

        for (int i = 0; i < datos.Length; i++)
        {
            datos[i].Folio = aleatorio.Next(1000, 100000);
            datos[i].Producto = nombresProductos[i];
            datos[i].Cantidad = aleatorio.Next(1, 21);
        }
    }

    // Ordena los registros utilizando Radix Sort
    static void OrdenarPorFolio(RegistroVenta[] datos,
        ref int pasadas, ref int movimientos)
    {
        if (datos.Length == 0)
            return;

        int folioMayor = datos[0].Folio;

        // Busca el folio mayor para conocer sus posiciones decimales
        for (int i = 1; i < datos.Length; i++)
        {
            if (datos[i].Folio > folioMayor)
                folioMayor = datos[i].Folio;
        }

        RegistroVenta[] auxiliar = new RegistroVenta[datos.Length];

        // Ordena por unidades, decenas, centenas y las siguientes posiciones
        for (long posicion = 1;
            folioMayor / posicion > 0; posicion *= 10)
        {
            pasadas++;

            int[] conteo = new int[10];

            // Cuenta la frecuencia de cada digito del folio
            for (int i = 0; i < datos.Length; i++)
            {
                int digito = (int)((datos[i].Folio / posicion) % 10);
                conteo[digito]++;
            }

            // Acumula las posiciones para distribuir los registros
            for (int i = 1; i < 10; i++)
            {
                conteo[i] += conteo[i - 1];
            }

            // Distribuye las ventas en el arreglo auxiliar
            for (int i = datos.Length - 1; i >= 0; i--)
            {
                int digito = (int)((datos[i].Folio / posicion) % 10);

                auxiliar[--conteo[digito]] = datos[i];
                movimientos++;
            }

            // Copia los registros completos al arreglo original
            for (int i = 0; i < datos.Length; i++)
            {
                datos[i] = auxiliar[i];
                movimientos++;
            }

            // Evita un posible desbordamiento
            if (posicion > long.MaxValue / 10)
                break;
        }
    }

    // Muestra la informacion de las ventas
    static void MostrarVentas(string titulo, RegistroVenta[] datos)
    {
        Console.WriteLine("\n" + titulo);
        Console.WriteLine("------------------------------------------");

        for (int i = 0; i < datos.Length; i++)
        {
            Console.WriteLine(
                "Folio: " + datos[i].Folio +
                " | Producto: " + datos[i].Producto +
                " | Cantidad: " + datos[i].Cantidad);
        }

        Console.WriteLine("------------------------------------------");
    }
}
