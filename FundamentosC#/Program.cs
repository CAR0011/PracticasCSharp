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

/*Console.WriteLine("Ingrese su nombre: ");
string nombreUsuario = Console.ReadLine();

Console.WriteLine("Ingrese Nota 1:");
double not1 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Ingrese Nota 2:");
double not2 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Ingrese Nota 3:");
double not3 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Ingrese Nota 4:");
double not4 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine($"El promedio de {nombreUsuario} es: {(not1 + not2 + not3 + not4) / 4}");*/


//////////////////////////////////////////////////////////////////////////////////////////////
 /*int intentos =0;
string usuario = "Cesar";
string contra = "1234";

while(intentos < 3)
{
    Console.WriteLine("Ingrese su usuario");
        string usuarioingresado = Console.ReadLine();
    Console.WriteLine("Ingrese su contrasena");
    string contrasenaingresada = Console.ReadLine();

    if (contrasenaingresada == contra && usuarioingresado == usuario)
    {
        Console.WriteLine("Bienvenido al sistema");
    }
    else{
        intentos++;
        Console.WriteLine($"Usuario o contrasena incorrecta, sus intentos restantes son {3-intentos}");
    } 
}
Console.WriteLine("ya no tiene mas intentos");*/

///////////////////////////////////////////////////////////////////////////////

/*double a = 5;
double b = Math.Sqrt(a);

Console.WriteLine("La potencia del numero es " + b);*/

//////////////////////////////////////////////////////////////////////////////////
Random aleatorio = new Random();
int numeroAleatorio = aleatorio.Next(1, 101);
int ganador = 20;

if (numeroAleatorio == ganador)
{
    Console.WriteLine($"Felicidades, el numero aleatorio es {numeroAleatorio} y es igual al numero ganador {ganador}");
}
else
{
    Console.WriteLine("PERDISTE EL NUMERO QUE SALIO ES " + numeroAleatorio);
}


//////////////////////////////////////////////////////////////////////////////////
//calculemos la hipotenusa//

    /*Console.WriteLine("Ingrese el cateto a: ");
double catetoA = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Ingrese el cateto b: ");
double catetoB = Convert.ToDouble(Console.ReadLine());

double hipotenusa = 0;

hipotenusa = Math.Sqrt(Math.Pow(catetoA, 2) + Math.Pow(catetoB, 2));

Console.WriteLine($"La hipotenusa es: {hipotenusa}");*/

/////////////////////////////////////////////////////////////////////////////

string fullnombre = "Cesar Antonio";
string number = "504 8840-8318";
number = number.Replace(" ", "-").Replace("-"," ");
fullnombre = fullnombre.ToUpper();
//fullnombre = fullnombre.ToLower();

Console.WriteLine(fullnombre);
Console.WriteLine(number);

//////////////////////////////////////////////////////////////////////////////

/*Console.WriteLine("Ingrese el dia");
string dia = Console.ReadLine();

switch (dia)
{
    case "Lunes":
        Console.WriteLine("Hoy es lunes");
        break;
        case "Martes":
        Console.WriteLine("Hoy es martes");
        break;
}
*/
////////////////////////////////////////////////////////////////////

//arreglos
string[] colores = {"Rojo", "azul", "verde"};

for (int i = 0; i < colores.Length; i++)
{
    Console.WriteLine(colores[i]);
}

//////////////////////////////////////////////////////////////////////
///
foreach (string s in colores)
{
    Console.WriteLine(s);
    
}

////////////////////////////////////////////////////////////////////////

//metodos en c# para reautilizarlo.

static void saludar(string nombre)
{
    Console.WriteLine($"Hola perrito {nombre}" );
}

Console.WriteLine("ingresa tu nombre: ");
string entrada = Console.ReadLine();

if(entrada == "")
{
    Console.WriteLine("Inresa tu nombre pendejo");
}
else
{
    saludar(entrada);
}
////////////////////////////////////////////////////]

Console.WriteLine("Ingrese numero 1: ");
double x = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Ingrese numero 2: ");
double y = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("El resultado es:"+ multiplicar(x,y));
static double multiplicar(double x, double y)
{
    return x*y;
}

