// =====================
// 1. Variables y Tipos
// =====================

// a) Declarar una variable con el nombre de una empresa y mostrarla por consola.

string nombreEmpresa = "Facultad Austral";
Console.WriteLine(nombreEmpresa); 

// b) Declarar una variable con la cantidad de empleados y mostrarla por consola.

int cantidadEmpleados = 150;
Console.WriteLine(cantidadEmpleados);

// c) Declarar una variable decimal con el ingreso mensual estimado.

decimal ingresoMensual = 175000.50m;
Console.WriteLine(ingresoMensual);

// d) Mostrar por consola un mensaje que diga el nombre de la empresa, cantidad e empleados e ingreso.

Console.WriteLine($"La empresa {nombreEmpresa} tiene {cantidadEmpleados} empleados y un ingreso mensual de {ingresoMensual} millones.");

// ==============
// 2. Operadores
// ==============

// a) Declarar dos precios de productos y calcular el total de los dos con IVA.

double precioProducto1 = 550.00;
double precioProducto2 = 750.00;
double iva = 0.21; // IVA del 21%
double totalConIva = (precioProducto1 + precioProducto2) * (1 + iva);

Console.WriteLine($"El total de los productos con IVA es de: {totalConIva}");

// b) En base a la siguiente variable -> int ingresoAnual = 1500;
//    Hacer otra variable que represente el ingreso mensual y mostrarla por consola.

int ingresoAnual = 1500;
int ingresoMensualCalculado = ingresoAnual / 12;
Console.WriteLine($"El ingreso mensual calculado es de {ingresoMensualCalculado}");

// c) Crear una variable que represente si el ingreso anual es mayor a 1000 o no.

bool esIngresoMayorA1000 = ingresoAnual > 1000;
Console.WriteLine($"¿El ingreso anual es mayor a 1000? {esIngresoMayorA1000}");

// d) Calcular cuánto gana una empresa por mes si su ingreso anual es 1500
//    y tiene que pagar 12% de impuestos al estado.

double impuestos = 0.12; // 12% de impuestos
double ingresoMensualNeto = ingresoMensualCalculado * (1 - impuestos);
Console.WriteLine($"El ingreso mensual neto después de impuestos es de {ingresoMensualNeto}");


// ==========================
// 3. Estructuras de Control
// ==========================

// a) En base a la cantidad de empleados de una empresa, mostrar por consola el tamaño de la misma:
//     - Si tiene 10 o menos empleados → "Startup"
//     - Si tiene Entre 11 y 50 → "Pyme"
//     - Si tiene más de 50 → "Big"

int cantidadEmpleadosEmpresa = 150;

if (cantidadEmpleadosEmpresa <= 10)
{
    Console.WriteLine("Startup");
}
else if (cantidadEmpleadosEmpresa <= 50)
{
    Console.WriteLine("Pyme");
}
else
{
    Console.WriteLine("Big");
}

string cliente = "mayorista";
switch (cliente)
{
    case "mayorista":
        Console.WriteLine("Precio con descuento del 20%");
        break;
    case "minorista":
        Console.WriteLine("Precio con descuento del 50%");
        break;
    case "cliente final":
        Console.WriteLine("Precio con descuento del 80%");
        break;
    default:
        Console.WriteLine("Tipo de cliente no reconocido");
        break;
}
   
// b) En base al monto de inversión de una empresa, clasificar la inversión como:
//     - Si es menor a 10,000 → "Baja"
//     - Si está entre 10,000 y 100,000 → "Media"
//     - Si es mayor a 100,000 → "Alta"

double montoInversion = 75000.00;

if (montoInversion < 10000)
{
    Console.WriteLine("Baja");
}
else if (montoInversion <= 100000)
{
    Console.WriteLine("Media");
}
else
{
    Console.WriteLine("Alta");
}

// c) Según el tipo de cliente ("mayorista" o "minorista"), mostrar el precio final de un producto con descuento si corresponde:
//     - Si es mayorista → 20% de descuento
//     - Si es minorista → precio completo

string tipoCliente = "mayorista";
double precioProducto = 100.00;

if (tipoCliente == "mayorista")
{
    double descuento = 0.20; // 20% de descuento
    double precioFinal = precioProducto * (1 - descuento);
    Console.WriteLine($"Precio final para mayorista: {precioFinal}");
}
else if (tipoCliente == "minorista")
{
    Console.WriteLine($"Precio final para minorista: {precioProducto}");
}
else
{
    Console.WriteLine("Tipo de cliente no reconocido");
}

// d) Una distribuidora tiene 20 unidades de cerveza en stock. Un cliente solicita 25 unidades.
//    Verificar si hay suficiente stock para concretar la venta:
//     - Si alcanza, mostrar por consola: "Venta confirmada. Cervezas en stock suficientes."
//     - Si no alcanza, mostrar: "No hay suficientes cervezas en stock. Faltan X unidades."
//       (donde X debe calcularse dinámicamente en base a las variables)

int stockCervezas = 20;
int unidadesSolicitadas = 25;
if (unidadesSolicitadas <= stockCervezas)
{
    Console.WriteLine("Venta confirmada. Cervezas en stock suficientes.");
}
else
{
    int unidadesFaltantes = unidadesSolicitadas - stockCervezas;
    Console.WriteLine($"No hay suficientes cervezas en stock. Faltan {unidadesFaltantes} unidades.");
}


// ==========
// 4. Bucles
// ==========

// a) Mostrar los primeros 10 números naturales usando un for.

for (int i = 1; i <= 10; i++) // for (inicializar, condicion, actualizacion) {}
{
    Console.WriteLine(i);
}

// b) Dado este array que representa las ventas de una empresa:
//    int[] ventasMensuales = { 1000, 1200, 950, 1100 };
//    Sumar las ventas mensuales con un foreach y mostrar el total por consola.

int[] ventasMensuales = { 1000, 1200, 950, 1100 };
int totalVentas = 0;

foreach (int venta in ventasMensuales)
{
    totalVentas += venta;
}
Console.WriteLine($"El total de ventas mensuales es: {totalVentas}");

// c) Hacer una cuenta regresiva del 5 al 1 con while.

int cuentaRegresiva = 5;
while (cuentaRegresiva > 0)
{
    Console.WriteLine(cuentaRegresiva);
    cuentaRegresiva--;
}

// d) Simular un login: pedir usuario hasta que ingrese "admin" con do-while.
string usuario;
do
{
    Console.Write("Ingrese el usuario: ");
    usuario = Console.ReadLine();
} while (usuario != "admin");


// =============
// 5. Funciones
// =============

// a) Crear una función que reciba el ingreso mensual y devuelva el anual.
//    Llamar a la función y mostrar el resultado en consola.

// b) Crear una función que reciba una edad y devuelva si es mayor o menor de edad.
//    Llamar a la función y mostrar el resultado en consola.

// c) Crear una función que reciba el precio y el tipo de cliente y devuelva el precio final con o sin descuento.
//    Llamar a la función y mostrar el resultado en consola.


// ===================
// 6. Listas y arrays
// ===================

// a) Crear un array con nombres de 3 productos y mostrarlos por consola.

// b) Crear un array con los ingresos trimestrales (double) y calcular el total anual.

// c) Mostrar el producto más vendido de un array con cantidades vendidas.

// d) Crear una lista de precios y calcular el promedio.
//    Usar List<double> para practicar con listas.
