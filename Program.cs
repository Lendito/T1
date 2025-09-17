using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace PruebaT1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // DATOS
            int tipoCliente;
            double precioBase = 0, descuentoRate = 0, descuentoAplicado = 0, precioFinal = 0, precioDespDesc = 0, IGV = 0;
            string descripcionTipo, nombreProducto;
            const double IGV_RATE = 0.18;

            // ENTRADA
            Console.WriteLine("=== FACTURACION - TIENDA DE TECNOLOGIA ===");

            Console.Write("Ingrese nombre del producto: ");
            nombreProducto = Console.ReadLine();

            Console.Write("Ingrese el precio base: ");
            if (!double.TryParse(Console.ReadLine(), out precioBase))  
            {
                Console.WriteLine("Error: Ingrese un número válido");
                return;
            }
            if (precioBase < 0)
            {
                Console.WriteLine("Error: El precio no puede ser negativo.");
                return;
            }

            Console.Write("Ingrese tipo de cliente (1 = Frecuente, 2 = Nuevo, 3 = Corporativo): ");
            if (!int.TryParse(Console.ReadLine(), out tipoCliente)) 
            {
                Console.WriteLine("Error: Tipo de cliente inválido");
                return;
            }

            // PROCESO
            switch (tipoCliente)
            {
                case 1:
                    descuentoRate = 0.10;
                    descripcionTipo = "Frecuente";
                    break;
                case 2:
                    descuentoRate = 0.00;
                    descripcionTipo = "Nuevo";
                    break;
                case 3:
                    descuentoRate = 0.15;
                    descripcionTipo = "Corporativo";
                    break;
                default:
                    Console.WriteLine("Error: tipo de cliente inválido (solo 1, 2 o 3).");
                    return;
            }
            
            descuentoAplicado = precioBase * descuentoRate;
            precioDespDesc = precioBase - descuentoAplicado;
            IGV = precioDespDesc * IGV_RATE;
            precioFinal = precioDespDesc + IGV;

            // SALIDA
            Console.WriteLine("\n=== FACTURA ===");
            Console.WriteLine("Producto: " + nombreProducto);
            Console.WriteLine("Precio base: " + precioBase);
            Console.WriteLine("Tipo de cliente: " + descripcionTipo);
            Console.WriteLine("Descuento aplicado: " + descuentoAplicado);
            Console.WriteLine("Precio sin IGV: " + precioDespDesc);
            Console.WriteLine("IGV (18%): " + IGV);
            Console.WriteLine("Precio final a pagar: " + precioFinal);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();


        }
    }
}
