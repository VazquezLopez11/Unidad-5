
using System;

class Programa
{
    static void Main()
    {
        const int CANTIDAD = 10;

        string[] nombresProductos = new string[CANTIDAD];
        decimal[] costos = new decimal[CANTIDAD];

        RegistrarProductos(nombresProductos, costos);

        MostrarInventario("Inventario original", nombresProductos, costos);

        int totalComparaciones = 0;
        int totalIntercambios = 0;

        OrdenarPrecios(nombresProductos, costos,
            ref totalComparaciones, ref totalIntercambios);

        MostrarInventario("Inventario ordenado por precio",
            nombresProductos, costos);

        Console.WriteLine("\nComparaciones realizadas: " + totalComparaciones);
        Console.WriteLine("Intercambios realizados: " + totalIntercambios);

        Console.WriteLine("\nProducto mas barato: " +
            nombresProductos[0] + " ($" + costos[0] + ")");

        Console.WriteLine("Producto mas caro: " +
            nombresProductos[CANTIDAD - 1] + " ($" + costos[CANTIDAD - 1] + ")");

        Console.ReadKey();
    }

    // Registra los nombres y costos de los productos
    static void RegistrarProductos(string[] nombres, decimal[] precios)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            do
            {
                Console.Write("Nombre del producto " + (i + 1) + ": ");
                nombres[i] = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombres[i]))
                    Console.WriteLine("El nombre no puede quedar vacio.");

            } while (string.IsNullOrWhiteSpace(nombres[i]));

            precios[i] = CapturarPrecio();
        }
    }

    // Valida que el precio ingresado sea correcto
    static decimal CapturarPrecio()
    {
        decimal valor;

        Console.Write("Ingrese el precio: $");

        while (!decimal.TryParse(Console.ReadLine(), out valor) || valor < 0)
        {
            Console.Write("Precio incorrecto. Vuelva a ingresarlo: $");
        }

        return valor;
    }

    // Ordena los productos de menor a mayor precio usando Burbuja
    static void OrdenarPrecios(string[] nombres, decimal[] precios,
        ref int comparaciones, ref int intercambios)
    {
        for (int i = 0; i < precios.Length - 1; i++)
        {
            bool huboMovimiento = false;

            for (int j = 0; j < precios.Length - 1 - i; j++)
            {
                comparaciones++;

                if (precios[j] > precios[j + 1])
                {
                    decimal precioTemporal = precios[j];
                    precios[j] = precios[j + 1];
                    precios[j + 1] = precioTemporal;

                    string productoTemporal = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = productoTemporal;

                    intercambios++;
                    huboMovimiento = true;
                }
            }

            if (!huboMovimiento)
                break;
        }
    }

    // Muestra los productos y sus respectivos precios
    static void MostrarInventario(string encabezado, string[] nombres,
        decimal[] precios)
    {
        Console.WriteLine("\n" + encabezado);

        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine(nombres[i] + " - $" + precios[i]);
        }
    }
}
