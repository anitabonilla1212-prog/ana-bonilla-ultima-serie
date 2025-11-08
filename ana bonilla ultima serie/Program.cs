using System;

namespace ProgramaDatosPersonales
{
    class Program
    {
        // Datos personales de Ana Gabriela Bonilla
        static string nombreCompleto = "Ana Gabriela Bonilla";
        static string carne = "1790257238";
        static string dpi = "3092205210609";
        static string fechaNacimiento = "12-12-2004";

        static void Main(string[] args)
        {
            int opcion;
            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                Console.Write("Seleccione una opción (1-6): ");

                // Validar que la entrada sea un número
                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    ProcesarOpcion(opcion);
                }
                else
                {
                    Console.WriteLine("\nError: Por favor ingrese un número válido.");
                    opcion = 0;
                }

                if (opcion == 6)
                {
                    continuar = false;
                }
                else
                {
                    Console.Write("\n¿Desea realizar otra operación? (s/n): ");
                    string respuesta = Console.ReadLine();

                    if (!string.IsNullOrEmpty(respuesta) && respuesta.ToLower() == "s")
                    {
                        Console.Clear();
                    }
                    else
                    {
                        continuar = false;
                    }
                }
            }

            Console.WriteLine("\n¡Gracias por usar el programa, Ana Gabriela Bonilla!");
        }

        // Método para mostrar el menú
        static void MostrarMenu()
        {
            Console.WriteLine("==============================");
            Console.WriteLine("      MENÚ DE OPCIONES");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Mostrar nombre completo");
            Console.WriteLine("2. Mostrar Carné");
            Console.WriteLine("3. Mostrar DPI");
            Console.WriteLine("4. Mostrar Fecha de Nacimiento");
            Console.WriteLine("5. Calcular Factorial de un número");
            Console.WriteLine("6. Salir");
            Console.WriteLine("==============================");
        }

        // Método para procesar las opciones
        static void ProcesarOpcion(int opcion)
        {
            switch (opcion)
            {
                case 1:
                    MostrarNombreCompleto();
                    break;
                case 2:
                    MostrarCarne();
                    break;
                case 3:
                    MostrarDPI();
                    break;
                case 4:
                    MostrarFechaNacimiento();
                    break;
                case 5:
                    CalcularFactorial();
                    break;
                case 6:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Por favor seleccione entre 1 y 6.");
                    break;
            }
        }

        // Métodos de datos personales
        static void MostrarNombreCompleto()
        {
            Console.WriteLine($"Nombre completo: {nombreCompleto}");
        }

        static void MostrarCarne()
        {
            Console.WriteLine($"Carné: {carne}");
        }

        static void MostrarDPI()
        {
            Console.WriteLine($"DPI: {dpi}");
        }

        static void MostrarFechaNacimiento()
        {
            Console.WriteLine($"Fecha de Nacimiento: {fechaNacimiento}");
        }

        // Método para calcular factorial
        static void CalcularFactorial()
        {
            Console.Write("Ingrese un número entero positivo para calcular su factorial: ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int numero) && numero >= 0)
            {
                long resultado = CalcularFactorialRecursivo(numero);
                Console.WriteLine($"\nEl factorial de {numero} es: {resultado}");

                Console.Write("Proceso: ");
                for (int i = numero; i >= 1; i--)
                {
                    Console.Write(i);
                    if (i > 1)
                        Console.Write(" × ");
                }
                Console.WriteLine($" = {resultado}");
            }
            else
            {
                Console.WriteLine("Error: Por favor ingrese un número entero positivo válido.");
            }
        }

        // Método recursivo para calcular factorial
        static long CalcularFactorialRecursivo(int n)
        {
            if (n == 0)
                return 1;
            else
                return n * CalcularFactorialRecursivo(n - 1);
        }
    }
}
