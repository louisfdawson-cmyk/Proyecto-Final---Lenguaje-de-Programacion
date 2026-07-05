using System;

public class PedirDatos
{
    
    static string Pais;
    static string Auto;
    static int Cantidad;

    public static void PedirPais()
    {
        SalidadeDatos.Encabezado();
        Console.SetCursorPosition(0, 7); Console.WriteLine("1. Estados Unidos     2.Francia     3.Italia");
        Console.SetCursorPosition(0, 6); Console.Write("Ingrese el código del país (1-3):");
        Pais =Console.ReadLine();

        while (Pais != "1" && Pais != "2" && Pais != "3")
        {
            Console.Clear();
            SalidadeDatos.Encabezado();
            Console.SetCursorPosition(0, 5); Console.WriteLine("Código de país inválido. Ingrese un código válido (1-3):");
            Console.SetCursorPosition(0, 7); Console.WriteLine("1. Estados Unidos     2.Francia     3.Italia");
            Console.SetCursorPosition(0, 6); Console.Write("Ingrese el código del país (1-3):");
            Pais = Console.ReadLine();
        }
        PedirAuto();
        PedirCantidad();
        Pasardatos();
    }

    public static void PedirAuto()
    {
        Console.Clear();
        SalidadeDatos.Encabezado();
        Console.SetCursorPosition(0, 7);Console.WriteLine("F. Ferrari     L. Lamborghini     P. Porsche");
        Console.SetCursorPosition(0, 6);Console.Write("Ingrese el código del auto (F, L, P): ");
        Auto = Console.ReadLine().ToUpper();

        while (Auto != "F" && Auto != "L" && Auto != "P")
        {
            Console.Clear();
            SalidadeDatos.Encabezado();
            Console.SetCursorPosition(0, 5);Console.WriteLine("Código de auto inválido. Ingrese un código válido (F, L, P).");
            Console.SetCursorPosition(0, 7);Console.WriteLine("F. Ferrari     L. Lamborghini     P. Porsche");
            Console.SetCursorPosition(0, 6);Console.Write("Ingrese el código del auto (F, L, P): ");
            Auto = Console.ReadLine().ToUpper();
        }

        
    }

    public static void PedirCantidad()
    {
        Console.Clear();
        SalidadeDatos.Encabezado();
        Console.SetCursorPosition(0, 6);Console.Write("Ingrese la cantidad vendida: ");

        while (!int.TryParse(Console.ReadLine(), out Cantidad))
        {
            Console.Clear();
            SalidadeDatos.Encabezado();
            Console.SetCursorPosition(0, 5);Console.WriteLine("Cantidad inválida. Debe ser mayor que 0.");
            Console.SetCursorPosition(0, 6);Console.Write("Ingrese la cantidad vendida: ");
        }
        
    }   

    public static void Pasardatos()
    {
        Procesoo.Matrices(Pais, Auto, Cantidad);
    }
}

