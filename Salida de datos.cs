using System;
using static System.Net.WebRequestMethods;

public class SalidadeDatos
{
    static string[] paises =
    {
    "Estados Unidos",
    "Francia",
    "Italia"
    };


    public static void pedirdatos()
    {
        PedirDatos.PedirPais();
    }
    public static void Encabezado()
    {
        Console.Clear();
        Console.SetCursorPosition(56, 1); Console.WriteLine("SPORTS AUTOS");
        Console.SetCursorPosition(45, 2); Console.WriteLine("INFORME ANUAL POR PAIS Y MARCA DE AUTO");
        Console.SetCursorPosition(48, 3); Console.WriteLine("-----------------------------");
    }

    public static void precios()
    {
        Console.SetCursorPosition(8, 5); Console.WriteLine("Tabla de precios:");
        Console.SetCursorPosition(1, 7); Console.WriteLine("     Marca        Precio unitario");
        Console.SetCursorPosition(1, 8); Console.WriteLine("F. Ferrari          220,000");
        Console.SetCursorPosition(1, 9); Console.WriteLine("L. Lamborghini      180,000");
        Console.SetCursorPosition(1, 10); Console.WriteLine("P. Porsche 911      100,000");
    }

    public static void ClasificarDatos(int[,] ventas, int totalPais0, int totalPais1, int totalPais2, int totales)
    {
        Console.SetCursorPosition(1, 13); Console.WriteLine("       Pais       ||     Ferrari     ||     Lamborguini     ||      Porsche 911     ||");
        for (int fila = 14; fila <= 20; fila++)
        {
            Console.SetCursorPosition(1, fila); Console.WriteLine("                  ||                 ||                     ||                      ||");
        }

        Console.SetCursorPosition(3, 14); Console.WriteLine(paises[0]); //Estados Unidos
        Console.SetCursorPosition(27, 14); Console.WriteLine(ventas[0, 0]); Console.SetCursorPosition(46, 14); Console.WriteLine(ventas[0, 1]); Console.SetCursorPosition(70, 14); Console.WriteLine(ventas[0, 2]);

        Console.SetCursorPosition(3, 15); Console.WriteLine(paises[1]); //Francia
        Console.SetCursorPosition(27, 15); Console.WriteLine(ventas[1, 0]); Console.SetCursorPosition(46, 15); Console.WriteLine(ventas[1, 1]); Console.SetCursorPosition(70, 15); Console.WriteLine(ventas[1, 2]);

        Console.SetCursorPosition(3, 16); Console.WriteLine(paises[2]); //Italia
        Console.SetCursorPosition(27, 16); Console.WriteLine(ventas[2, 0]); Console.SetCursorPosition(46, 16); Console.WriteLine(ventas[2, 1]); Console.SetCursorPosition(70, 16); Console.WriteLine(ventas[2, 2]);

        Console.SetCursorPosition(92, 13); Console.WriteLine("Totales");
        Console.SetCursorPosition(92, 14); Console.WriteLine(totalPais0);
        Console.SetCursorPosition(92, 15); Console.WriteLine(totalPais1);
        Console.SetCursorPosition(92, 16); Console.WriteLine(totalPais2);
        Console.SetCursorPosition(92, 20); Console.WriteLine(totales);
    }

    public static void Masclasificacion(int TotalesFe, int TotalesLa, int TotalesPo,  string PaisMayor, int CantidadTotal, int MontoTotal)
    {
        Console.SetCursorPosition(1, 19); Console.WriteLine("-----------------------------------------------------------------------------------------------------");
        Console.SetCursorPosition(3, 20); Console.WriteLine("T. Auto");
        Console.SetCursorPosition(27, 20); Console.WriteLine(TotalesFe); Console.SetCursorPosition(46, 20); Console.WriteLine(TotalesLa); Console.SetCursorPosition(70, 20); Console.WriteLine(TotalesPo);

        Console.SetCursorPosition(1, 22); Console.WriteLine("----------------------------------------------------------------------------------------");
        Console.SetCursorPosition(3, 23); Console.WriteLine("Pais mayor vendedor: " + PaisMayor);//Pais con mas ventas
        Console.SetCursorPosition(47, 23); Console.WriteLine("Cantidad:" + CantidadTotal);
        Console.SetCursorPosition(70, 23); Console.WriteLine("Monto:" + MontoTotal);
       
    }

    public static void Otraclasificacionmas( string AutoMayor, int cantidadtotal, int montototal, int Cantidadtotal, int Montototal)
    {

        Console.SetCursorPosition(1, 24); Console.WriteLine("----------------------------------------------------------------------------------------");
        Console.SetCursorPosition(3, 25); Console.WriteLine("Tipo de auto + vendido: " + AutoMayor);//Auto con mas ventas
        Console.SetCursorPosition(47, 25); Console.WriteLine("Cantidad:" + cantidadtotal);
        Console.SetCursorPosition(70, 25); Console.WriteLine("Monto:" + montototal);

        Console.SetCursorPosition(1, 26); Console.WriteLine("----------------------------------------------------------------------------------------");
        Console.SetCursorPosition(3, 27); Console.WriteLine("Cantidad total de autos vendidos: " + Cantidadtotal); //Cantidad Total de autos vendidos

        Console.SetCursorPosition(1, 28); Console.WriteLine("--------------------------------------------");
        Console.SetCursorPosition(3, 29); Console.WriteLine("Monto total de autos vendidos: " + Montototal); //Monto total de los autos
    }
}
