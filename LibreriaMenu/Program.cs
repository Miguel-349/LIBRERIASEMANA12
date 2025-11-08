using System;

namespace LibreriaMenu
{
    internal class Menu
    {
        public static int MostrarMenuLibreria()
        {
            string[] arregloMenu = { "Registrar", "Mostrar", "Modificar", "Eliminar", "Salir" };
            int index = 0;
            ConsoleKey tecla;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("========================================");
                Console.WriteLine("    MENÚ PRINCIPAL: GESTIÓN DE LIBRERÍA");
                Console.WriteLine("========================================");
                Console.ResetColor();

                for (int i = 0; i < arregloMenu.Length; i++)
                {
                    if (i == index)
                    {
                        Console.BackgroundColor = ConsoleColor.Magenta;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write($"  {arregloMenu[i]}  ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write($"  {arregloMenu[i]}  ");
                    }
                }

                Console.WriteLine();

                ConsoleKeyInfo info = Console.ReadKey(true);
                tecla = info.Key;

                if (tecla == ConsoleKey.RightArrow)
                {
                    index = (index + 1) % arregloMenu.Length;
                }
                else if (tecla == ConsoleKey.LeftArrow)
                {
                    if (index == 0)
                    {
                        index = arregloMenu.Length - 1;
                    }
                    else
                    {
                        index--;
                    }
                }

            } while (tecla != ConsoleKey.Enter);

            return index;
        }

        static void Main(string[] args)
        {
            Libreria libros = new Libreria();

            int opcion;

            do
            {
                opcion = MostrarMenuLibreria();

                switch (opcion)
                {
                    case 0: 
                        libros.Registrar();
                        break;
                    case 1: 
                        libros.Mostrar();
                        break;
                    case 2: 
                        libros.Modificar();
                        break;
                    case 3: 
                        libros.Eliminar();
                        break;
                    case 4:
                        Console.Clear();
                        Console.BackgroundColor = ConsoleColor.DarkBlue;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("\n  Aplicación de Librería Finalizada.  \n");
                        Console.ResetColor();
                        Console.WriteLine("Presiona cualquier tecla para cerrar la ventana...");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 4);
        }
    }
}