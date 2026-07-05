//La compañía SPORT AUTOS vendedora de exclusivos autos deportivos, con su casa
//matriz en Panamá y una sucursal en cada uno de los siguientes países: Estados Unidos,
//Francia e Italia.
//El Gerente General de esta compañía le ha solicitado a su centro de cómputo que le
//confeccione un algoritmo y programa para visualizar el estado de ventas con sus
//respectivos montos por sucursal y por tipo de auto. Además, deberá presentar los
//totales por sucursal y tipo de auto. El país y el tipo de auto con mayor venta con sus
//respectivos montos.

//Datos de entrada:
//-Código de país(1 ... 3)
//1.Estados Unidos 2. Francia 3. Italia
//- Código de auto (F, L, P)
//F. Ferrari L. Lamborgini P. Porsche
//- Cantidad vendida

//Tabla de precios:
// Marca Precio unitario
//F. Ferrari 220,000
//L. Lamborgini 180,000
//P. Porsche 911 100,000

class Principal
{
    static void Main(string[] args)
    {
        string Resp;

        do
        {
            PedirDatos.PedirPais();
            Console.SetCursorPosition(51, 8);Console.Write("Presiona S para continuar y cualquier otra para salir =");
            Resp=Console.ReadLine().ToUpper();
        } 
        while(Resp == "S");
        Console.ReadKey();
    }
}