using System;
using System.ComponentModel;

public class Procesoo
{
    
    static string[] paises = new string[3];
    static string[] autos = new string [3];
    static public int[,] ventas = new int [3,3];//Matriz para almacenar los montos de ventas por país y tipo de auto
    static public int[] CantidadE = new int[3];//Cantidad de autos vendidos por país
    static public int[] MontoE = new int[3];//Monto de ventas por país
    static public int[] CantidadA = new int[3];//Cantidad de autos vendidos 
    static public int[] MontoA = new int[3];//Monto de ventas por tipo de auto

    //Declarar variables para almacenar los totales por país y por tipo de auto
    static public int TotalesFe = 0;
    static public int TotalesLa = 0;
    static public int TotalesPo = 0;
    static public int totales = 0;
    static public int totalPais0 = 0;
    static public int totalPais1 = 0;
    static public int totalPais2 = 0;
    static public string PaisMayor = "";
    static public string AutoMayor = "";



    public static void Matrices(String Pais, String Auto, int Cantidad)
    {
        int fila = 0;
        int columna = 0;
        int monto = 0;

        switch (Auto)
        {
            case "F":
                autos[0] = "Ferrari";
                monto = 220000;
                columna = 0;
                MontoA[0] += monto * Cantidad;
                CantidadA[0] += Cantidad;
                break;

            case "L":
                autos[1] = "Lamborghini";
                monto = 180000;
                columna = 1;
                MontoA[1] += monto * Cantidad;
                CantidadA[1] += Cantidad;
                break;

            case "P":
                autos[2] = "Porsche 911";
                monto = 100000;
                columna = 2;
                MontoA[2] += monto * Cantidad;
                CantidadA[2] += Cantidad;
                break;

        }

        switch (Pais)
        {
            case "1":
                paises[0] = "Estados Unidos";
                fila=0;
                CantidadE[0] += Cantidad;
                MontoE[0] += monto * Cantidad;
                break;

            case "2":
                paises[1] = "Francia";
                fila=1;
                CantidadE[1] += Cantidad;
                MontoE[1] += monto * Cantidad;
                break;

            case "3":
                paises[2] = "Italia";
                fila=2;
                CantidadE[2] += Cantidad;
                MontoE[2] += monto * Cantidad;
                break;
        }

        
        CalcularTotales(fila, columna, monto, Cantidad, CantidadE, MontoE );


    }

    static void CalcularTotales(int fila, int columna, int monto, int Cantidad, int[] CantidadE, int[] MontoE)
    {
        int CantidadTotal = 0;//Pais
        int MontoTotal = 0;//Pais

        int cantidadtotal = 0;//Auto
        int montototal = 0;//Auto

        int Cantidadtotal = 0; // Total autos
        int Montototal = 0; // Total monto

        ventas[fila, columna] += monto * Cantidad;

        // Totales por tipo de auto
        TotalesFe = ventas[0, 0] + ventas[1, 0] + ventas[2, 0];
        TotalesLa = ventas[0, 1] + ventas[1, 1] + ventas[2, 1];
        TotalesPo = ventas[0, 2] + ventas[1, 2] + ventas[2, 2];
        totales = TotalesFe + TotalesLa + TotalesPo;

        // Totales por país
        totalPais0 = 0;
        totalPais1 = 0;
        totalPais2 = 0;

        for (int j = 0; j < 3; j++)
        {
            totalPais0 += ventas[0, j];
            totalPais1 += ventas[1, j];
            totalPais2 += ventas[2, j];
        }

        // ============================
        // PAIS MAYOR VENDEDOR
        // ============================

        if (totalPais0 > totalPais1 && totalPais0 > totalPais2)
        {
            PaisMayor = "Estados Unidos";
            CantidadTotal = CantidadE[0];
            MontoTotal = MontoE[0];
        }
        else if (totalPais1 > totalPais0 && totalPais1 > totalPais2)
        {
            PaisMayor = "Francia";
            CantidadTotal = CantidadE[1];
            MontoTotal = MontoE[1];
        }
        else if (totalPais2 > totalPais0 && totalPais2 > totalPais1)
        {
            PaisMayor = "Italia";
            CantidadTotal = CantidadE[2];
            MontoTotal = MontoE[2];
        }
        else
        {
            PaisMayor = "Empate entre países";

            if (totalPais0 == totalPais1)
            {
                CantidadTotal = CantidadE[0] + CantidadE[1];
                MontoTotal = MontoE[0] + MontoE[1];
            }
            else if (totalPais0 == totalPais2)
            {
                CantidadTotal = CantidadE[0] + CantidadE[2];
                MontoTotal = MontoE[0] + MontoE[2];
            }
            else
            {
                CantidadTotal = CantidadE[1] + CantidadE[2];
                MontoTotal = MontoE[1] + MontoE[2];
            }
        }

        // ============================
        // AUTO MAS VENDIDO
        // ============================

        if (TotalesFe > TotalesLa && TotalesFe > TotalesPo)
        {
            AutoMayor = "Ferrari";
            cantidadtotal = CantidadA[0];
            montototal = MontoA[0];
        }
        else if (TotalesLa > TotalesFe && TotalesLa > TotalesPo)
        {
            AutoMayor = "Lamborghini";
            cantidadtotal = CantidadA[1];
            montototal = MontoA[1];
        }
        else if (TotalesPo > TotalesFe && TotalesPo > TotalesLa)
        {
            AutoMayor = "Porsche 911";
            cantidadtotal = CantidadA[2];
            montototal = MontoA[2];
        }
        else
        {
            AutoMayor = "Empate entre autos";

            if (TotalesFe == TotalesLa)
            {
                cantidadtotal = CantidadA[0] + CantidadA[1];
                montototal = MontoA[0] + MontoA[1];
            }
            else if (TotalesFe == TotalesPo)
            {
                cantidadtotal = CantidadA[0] + CantidadA[2];
                montototal = MontoA[0] + MontoA[2];
            }
            else
            {
                cantidadtotal = CantidadA[1] + CantidadA[2];
                montototal = MontoA[1] + MontoA[2];
            }
        }

        // Totales generales
        Cantidadtotal = CantidadA[0] + CantidadA[1] + CantidadA[2];
        Montototal = MontoA[0] + MontoA[1] + MontoA[2];

        // Mostrar resultados
        SalidadeDatos.Encabezado();
        SalidadeDatos.precios();
        SalidadeDatos.ClasificarDatos(ventas, totalPais0, totalPais1, totalPais2, totales);
        SalidadeDatos.Masclasificacion(TotalesFe, TotalesLa, TotalesPo, PaisMayor, CantidadTotal, MontoTotal);
        SalidadeDatos.Otraclasificacionmas(AutoMayor, cantidadtotal, montototal, Cantidadtotal, Montototal);
    }
}







