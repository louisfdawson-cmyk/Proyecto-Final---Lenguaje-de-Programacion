using System;

public class SalidadeDatos
{
    public static void MostrarResultados(int Pais, string Auto, int Cantidad)
    {
        Console.Clear();

        Console.WriteLine("SPORTS AUTOS");
        Console.WriteLine("INFORME ANUAL POR PAIS Y MARCA DE AUTO");
        Console.WriteLine("-----------------------------");

        Console.WriteLine("País: " + Pais);
        Console.WriteLine("Auto: " + Auto);
        Console.WriteLine("Cantidad: " + Cantidad);
    }
}