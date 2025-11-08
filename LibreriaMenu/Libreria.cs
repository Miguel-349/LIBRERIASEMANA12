using System;
using System.Collections.Generic;
using System.Linq;

namespace LibreriaMenu
{
    public class Libreria
    {
        
        private List<string> nombres = new List<string>();
        private List<double> precios = new List<double>();

     
        private void Pausa()
        {
            Console.WriteLine("\n=============================================");
            Console.WriteLine("PRESIONA CUALQUIER TECLA PARA VOLVER AL MENÚ...");
            Console.WriteLine("=============================================\n");
            Console.ReadKey(true);
        }

        public void Registrar()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR NUEVO LIBRO ---");

            string nombre;
            while (true)
            {
                Console.Write("Ingrese nombre del libro: ");
                nombre = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: El nombre del libro no puede ser vacío o nulo.");
                    Console.ResetColor();
                    continue;
                }

                if (nombres.Contains(nombre, StringComparer.OrdinalIgnoreCase))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: Ya existe un libro con ese nombre.");
                    Console.ResetColor();
                    continue;
                }
                break;
            }

            double precio;
            while (true)
            {
                Console.Write("Ingrese precio del libro (máx. 1000): ");
                string inputPrecio = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(inputPrecio))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: El precio no puede ser vacío o nulo.");
                    Console.ResetColor();
                    continue;
                }

                if (!double.TryParse(inputPrecio, out precio))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: Ingrese un valor numérico válido para el precio.");
                    Console.ResetColor();
                    continue;
                }

                if (precio < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: El precio no puede ser negativo.");
                    Console.ResetColor();
                    continue;
                }

                if (precio > 1000)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: El precio máximo permitido es 1000.");
                    Console.ResetColor();
                    continue;
                }
                break;
            }

            nombres.Add(nombre);
            precios.Add(precio);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nLibro '{nombre}' registrado exitosamente con precio ${precio:F2}.");
            Console.ResetColor();
            Pausa();
        }

        public void Mostrar()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTROS ALMACENADOS ---");
            Console.WriteLine("-----------------------------");

            if (nombres.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No hay libros registrados.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"Total de libros: {nombres.Count}\n");
                Console.WriteLine("  N° | NOMBRE                 | PRECIO");
                Console.WriteLine("--------------------------------------------");
                Console.ResetColor();

                for (int i = 0; i < nombres.Count; i++)
                {
                    Console.WriteLine($" {i + 1,2} | {nombres[i],-20} | ${precios[i],8:F2}");
                }
                Console.WriteLine("--------------------------------------------");
            }
            Pausa();
        }

        public void Modificar()
        {
            Console.Clear();
            Console.WriteLine("--- MODIFICAR LIBRO ---");

            if (nombres.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No hay libros para modificar.");
                Console.ResetColor();
                Pausa();
                return;
            }

            Console.Write("Ingrese el nombre del libro a modificar: ");
            string nombreBusqueda = Console.ReadLine()?.Trim();
            int index = nombres.FindIndex(n => n.Equals(nombreBusqueda, StringComparison.OrdinalIgnoreCase));

            if (index == -1)
            {
                Pausa();
                return;
            }

            Console.WriteLine($"\nLibro encontrado: {nombres[index]} | Precio actual: ${precios[index]:F2}");
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine("Modificar Nombre (dejar vacío para mantener el actual):");
            string nuevoNombre;
            while (true)
            {
                Console.Write($"Nuevo Nombre ({nombres[index]}): ");
                nuevoNombre = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(nuevoNombre))
                {
                    nuevoNombre = nombres[index];
                    break;
                }

                int duplicadoIndex = nombres.FindIndex(n => n.Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase));

                if (duplicadoIndex != -1 && duplicadoIndex != index)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: El nuevo nombre ya existe en otro registro.");
                    Console.ResetColor();
                    continue;
                }

                if (string.IsNullOrWhiteSpace(nuevoNombre))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: El nombre no puede ser solo espacios.");
                    Console.ResetColor();
                    continue;
                }

                break;
            }

            Console.WriteLine("\nModificar Precio (deje vacío para mantener el actual):");
            double nuevoPrecio = precios[index]; 
            bool precioModificado = false;

            while (true)
            {
                Console.Write($"Nuevo Precio ({precios[index]:F2}): ");
                string inputPrecio = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(inputPrecio))
                {
                    break; 
                }

                if (!double.TryParse(inputPrecio, out double tempPrecio))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: Ingrese un valor numérico válido.");
                    Console.ResetColor();
                    continue;
                }

                if (tempPrecio < 0 || tempPrecio > 1000)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: El precio debe ser positivo y como máximo 1000.");
                    Console.ResetColor();
                    continue;
                }

                nuevoPrecio = tempPrecio;
                precioModificado = true;
                break;
            }

            if (nuevoNombre != nombres[index] || precioModificado)
            {
                nombres[index] = nuevoNombre;
                precios[index] = nuevoPrecio;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n¡Libro modificado exitosamente!");
                Console.WriteLine($"Nuevo valor: {nombres[index]} | ${precios[index]:F2}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nNo se realizaron cambios.");
                Console.ResetColor();
            }

            Pausa();
        }
        public void Eliminar()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR LIBRO ---");

            if (nombres.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No hay libros para eliminar.");
                Console.ResetColor();
                Pausa();
                return;
            }

            Console.Write("Ingrese el nombre del libro a eliminar: ");
            string nombreBusqueda = Console.ReadLine()?.Trim();

            int index = nombres.FindIndex(n => n.Equals(nombreBusqueda, StringComparison.OrdinalIgnoreCase));

            if (index == -1)
            {
                Pausa();
                return;
            }

            string nombreEliminado = nombres[index];
            double precioEliminado = precios[index];

            nombres.RemoveAt(index);
            precios.RemoveAt(index);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nLibro eliminado exitosamente:");
            Console.WriteLine($"  Nombre: {nombreEliminado}");
            Console.WriteLine($"  Precio: ${precioEliminado:F2}");
            Console.ResetColor();
            Pausa();
        }
    }
}