using System;

public class PedirDatos
{
    static string[] paises = { "Estados Unidos", "Francia", "Italia" };
    static string[] autos = { "Ferrari", "Lamborghini", "Porsche" };

    static int Pais;
    static string Auto;
    static int Cantidad;

    public static void PedirPais()
    {
        Console.WriteLine("Ingrese el código del país (1-3):");
        Console.WriteLine("1. Estados Unidos");
        Console.WriteLine("2. Francia");
        Console.WriteLine("3. Italia");

        Pais = Convert.ToInt32(Console.ReadLine());

        PedirAuto();
    }

    public static void PedirAuto()
    {
        Console.WriteLine("Ingrese el código del auto (F, L, P):");
        Console.WriteLine("F. Ferrari");
        Console.WriteLine("L. Lamborghini");
        Console.WriteLine("P. Porsche");

        Auto = Console.ReadLine().ToUpper();

        PedirCantidad();
    }

    public static void PedirCantidad()
    {
        Console.WriteLine("Ingrese la cantidad vendida:");
        Cantidad = Convert.ToInt32(Console.ReadLine());

        
    }
}

