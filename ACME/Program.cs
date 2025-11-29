using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el precio del equipo: ");
        double precioBase = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese la edad del comprador: ");
        int edad = Convert.ToInt32(Console.ReadLine());

 
        double precioConImpuesto = precioBase * 1.20;
        double descuento = 0;

        if (edad >= 25 && edad <= 35)
        {
            descuento = 0.07; 
        }
        else if (edad > 35)
        {
            descuento = 0.09; 
        }

        double precioFinal = precioConImpuesto - (precioConImpuesto * descuento);

        Console.WriteLine("El precio final a pagar es: " + precioFinal + " pesos");
    }
}
