using System;

namespace primer_actividad
{
    class Program
    {
        static void Main(string[] args)
        {
            // bebida 1
            Console.WriteLine("Ingrese el nombre de la bebida 1:");
            string nombre1 = Console.ReadLine();

            Console.WriteLine("Ingrese el tamaño:");
            string tamaño1 = Console.ReadLine();

            Console.WriteLine("Ingrese el precio:");
            double precio1 = Convert.ToDouble(Console.ReadLine());

            Bebida bebida1 = new Bebida(nombre1, tamaño1, precio1);


            //bebida 2
            Console.WriteLine("\nIngrese el nombre de la bebida 2:");
            string nombre2 = Console.ReadLine();

            Console.WriteLine("Ingrese el tamaño:");
            string tamaño2 = Console.ReadLine();

            Console.WriteLine("Ingrese el precio:");
            double precio2 = Convert.ToDouble(Console.ReadLine());

            Bebida bebida2 = new Bebida(nombre2, tamaño2, precio2);


            //bebida 3
            Console.WriteLine("\nIngrese el nombre de la bebida 3:");
            string nombre3 = Console.ReadLine();

            Console.WriteLine("Ingrese el tamaño:");
            string tamaño3 = Console.ReadLine();

            Console.WriteLine("Ingrese el precio:");
            double precio3 = Convert.ToDouble(Console.ReadLine());

            Bebida bebida3 = new Bebida(nombre3, tamaño3, precio3);


            // aplicar descuento a cualquiera de las 3 bebidas 
            bebida3.AplicarDescuento(10);

            Console.WriteLine("\n--- Preparación de bebidas ---");

            bebida1.Preparar();
            bebida2.Preparar();
            bebida3.Preparar();

            Console.WriteLine("\n--- Descripción de bebidas ---");

            bebida1.MostrarDescripcion();
            bebida2.MostrarDescripcion();
            bebida3.MostrarDescripcion();

            Console.ReadLine();
        }
    }
}


