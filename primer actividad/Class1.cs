using System;


namespace primer_actividad
{
    class Bebida
    {
        // Atributos privados de la clase 
        private string nombre;
        private string tamaño;
        private double precio;

        // Constructores 
        public Bebida(string nombre, string tamaño, double precio)
        {
            this.nombre = nombre;
            this.tamaño = tamaño;
            this.precio = precio;
        }

        // Método Preparar
        public void Preparar()
        {
            Console.WriteLine("En preparacion un " + nombre + " tamaño " + tamaño + "...");
        }

        // Método para aplicar descuento
        public void AplicarDescuento(double porcentaje)
        {
            double descuento = precio * porcentaje / 100;
            precio = precio - descuento;
        }

        // Método para mostrar descripción
        public void MostrarDescripcion()
        {
            Console.WriteLine("Esto es un " + nombre + " de tamaño " + tamaño + " con un costo de $" + precio);
        }
    }

}
