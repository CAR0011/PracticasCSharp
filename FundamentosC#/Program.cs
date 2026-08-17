// -- MI PRIMERA PRACTICA DE C# -- //

using System.Reflection.PortableExecutable;
using System.Runtime.Serialization.Formatters;

String nombre = "Cesar";
int edad = 25;
float altura = 1.76f;
decimal salario = 1500.50m;

string mensaje = $"Hola mi nombre es {nombre} y tengo {edad} a;os, mido {altura} y mi salario es {salario}";
Console.WriteLine(mensaje);

/////////////////////////////////////////////////

int nota1 = 100;
int nota2 = 95;
int nota3 = 80;

int promedio = (nota1 + nota2 + nota3) / 3;
Console.WriteLine(promedio);
if (promedio >= 95)
{
    Console.WriteLine("sos el mas guapo");
}
else if (promedio >= 90)
{
    Console.WriteLine("sos guapo");
}
else
{
    Console.WriteLine("sos feo");
}
/////////////////////////////////////////////////////////////////////////

int numero  = 10;

for (int i = 0; i <= 10; i++)
{
    Console.WriteLine($"{numero * i}");
}

/////////////////////////////////////////////////////////////////////////////

decimal montoCuota = 1250.50m;

for(int i=1; i<=6; i++)
{
    Console.WriteLine($"cuota #{i} = {montoCuota}");
}

///////////////////////////////////////////////////////////////////////////

decimal capital = 10000m;
decimal interes = 0.02m;
decimal valor = 0m;
for (int i = 1; i <= 12; i++)
{
    valor = capital * interes;
    capital += valor;
    Console.WriteLine(capital);
}

///////////////////////////////////////////////////////////////////////////////

decimal deuda = 3500m;
    decimal abono = 800m;
int mes = 0;

while(deuda > 0)
{
    mes++;
    if (abono > deuda)
    {
        deuda = 0m;
    }
    else
    {
        deuda  -= abono;
    }
    Console.WriteLine($"Tu deuda en el mes {mes}, es de L. {deuda}");
}
Console.WriteLine("FELICIDADES, YA NO TENES DEUDA NI MIERDA");

////////////////////////////////////////////////////////////////////////////////

int stock = 25;
int pedido = 4;
int contador = 0;

while(stock > 0)
{
    contador++;
    if(stock < pedido )
    {
        stock = 0;
    }
    else
    {
        stock -= pedido;
    }
    Console.WriteLine($"El stock del mes {contador} es de {stock}");
}      
Console.WriteLine("YA NO HAY STOCK");   

////////////////////////////////////////////////////////////////////////////////

 decimal monto  = 10000m;
 decimal retiro  = 1000m;
decimal comision = 40m;
int con = 0;
while (monto >= retiro)
{
    con++;
        monto = (monto + comision) - retiro;
    
    Console.WriteLine($"El rerito EXITOSO, su saldo actual es {monto}");
}
Console.WriteLine("YA NO TIENE SALDO");

//////////////////////////////////////////////////////////////////////////////////

decimal saldo = 250m;
decimal pasaje = 30m;
int viajes =0;

while (saldo >= pasaje)
{
    viajes++;
    if (viajes % 3 == 0)
    {
        saldo = saldo - (pasaje / 2);
    }
    else
    {
        saldo -= pasaje;   
    }
    Console.WriteLine($"Viaje {viajes} realizado, su saldo es {saldo}");
}
Console.WriteLine("SIN DINERO PARA VIAJAR, RACARGA POBRE DE MIERDA");

/////////////////////////////////////////////////////////////////////////////////////

// Un arreglo de cadenas con nombres de clientes
string[] clientes = { "Juan", "Maria", "Carlos", "Sonia" };

// Sintaxis: foreach (tipoVariable nombreIndividual in coleccion)
foreach (string cliente in clientes)
{
    Console.WriteLine($"Cliente registrado: {cliente}");
}


///////////////////////////////////////////////////////////////////
decimal[] cobros = {1500m, 500m, 300m};
decimal total = 0m;

foreach (decimal cobro in cobros)
{
   
    total += cobro;
    
    Console.WriteLine($"cobros realizados {cobro}");
}
Console.WriteLine($"Total de cobro realizado {total}");

//////////////////////////////////////////////////////////////////////

//cambiar valores de double a entero

double gravedad = 9.81;
int entero = Convert.ToInt32(gravedad);
Console.WriteLine(entero);

int n= 55;
double n2 = Convert.ToDouble(n);
Console.WriteLine(n2);

/////////////////////////////////////////////////////////////////////////

Console.Write("Ingrese su nombre: ");
string NombreUsuario = Console.ReadLine();

Console.WriteLine("Ingrese calificacion #1: ");
string not1 = Console.ReadLine();
Console.WriteLine("Ingrese calificacion #2: ");
string not2 = Console.ReadLine();
Console.WriteLine("Ingrese calificacion #3: ");
string not3 = Console.ReadLine();
Console.WriteLine("Ingrese calificacion #4: ");
string not4 = Console.ReadLine();

double prom = (Convert.ToDouble(not1) + Convert.ToDouble(not2) + Convert.ToDouble(not3) + Convert.ToDouble(not4)) / 4;
Console.WriteLine($"Hola {NombreUsuario} El promedio de las calificaciones es: {prom}");