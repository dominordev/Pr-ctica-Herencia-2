using System;
using System.Collections.Generic;

public class Hamburguesa
{
    private string nombre;
    private string pan;
    private string carne;
    private double precioBase;
    public int CalcularCantidadIngredientes()
    {
        return adicionales.Count;
    }

    private List<IngredienteExtra> adicionales = new List<IngredienteExtra>();
    private int maxAdicionales = 4;
    

    public Hamburguesa(string nombre, string pan, string carne, double precioBase)
    {
        this.nombre = nombre;
        this.pan = pan;
        this.carne = carne;
        this.precioBase = precioBase;
    }

    public virtual bool AgregarIngrediente(string nombre, double precio)
    {
        if (adicionales.Count < maxAdicionales)
        {
            adicionales.Add(new IngredienteExtra(nombre, precio));
            return true;
        }
        else
        {
            Console.WriteLine("No se pueden agregar más ingredientes.");
            return false;
        }
    }

    public virtual double CalcularPrecioTotal()
    {
        double total = precioBase;

        foreach (var item in adicionales)
        {
            total += item.Precio;
        }

        return total;
    }

    public virtual void MostrarDetalle()
    {
        Console.WriteLine($"Hamburguesa: {nombre}");
        Console.WriteLine($"Pan: {pan}");
        Console.WriteLine($"Carne: {carne}");
        Console.WriteLine($"Precio base: {precioBase}");

        foreach (var item in adicionales)
        {
            Console.WriteLine($"Ingrediente adicional: {item.Nombre} - {item.Precio}");
        }

        Console.WriteLine($"Precio total: {CalcularPrecioTotal()}");
    }
}

public class IngredienteExtra
{
    public string Nombre { get; set; }
    public double Precio { get; set; }

    public IngredienteExtra(string nombre, double precio)
    {
        Nombre = nombre;
        Precio = precio;
    }
}

public class HamburguesaSaludable : Hamburguesa
{
    public HamburguesaSaludable(string carne, double precioBase)
        : base("Hamburguesa Saludable", "Pan Integral", carne, precioBase)
    {
    }

    public override bool AgregarIngrediente(string nombre, double precio)
    {
        // Permitir hasta 6 ingredientes
        if (base.CalcularCantidadIngredientes() < 6)
        {
            return base.AgregarIngrediente(nombre, precio);
        }
        else
        {
            Console.WriteLine("Máximo de ingredientes saludables alcanzado.");
            return false;
        }
    }
}

public class HamburguesaPremium : Hamburguesa
{
    public HamburguesaPremium()
        : base("Hamburguesa Premium", "Pan Especial", "Carne Premium", 10.00)
    {
        base.AgregarIngrediente("Papitas", 3.50);
        base.AgregarIngrediente("Bebida", 2.50);
    }

    public override bool AgregarIngrediente(string nombre, double precio)
    {
        Console.WriteLine("No se pueden agregar ingredientes adicionales a la hamburguesa premium.");
        return false;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Hamburguesa h1 = new Hamburguesa("Clásica", "Pan Normal", "Carne Res", 5.00);
        h1.AgregarIngrediente("Lechuga", 0.50);
        h1.AgregarIngrediente("Tomate", 0.75);
        h1.MostrarDetalle();

        Console.WriteLine("--------------");

        HamburguesaSaludable h2 = new HamburguesaSaludable("Pollo", 6.00);
        h2.AgregarIngrediente("Aguacate", 1.00);
        h2.AgregarIngrediente("Queso", 0.80);
        h2.MostrarDetalle();

        Console.WriteLine("--------------");

        HamburguesaPremium h3 = new HamburguesaPremium();
        h3.MostrarDetalle();
    }
}