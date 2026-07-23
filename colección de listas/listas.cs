// Crear la lista
List<string> nombres = ["Ana","Felipe"];
// Recorrer la lista
foreach (var nombre in nombres)
{
	Console.WriteLine($"Hola {nombre}.");
}
// Añadir elementos
nombres.Add("María");
nombres.Add("Guillermo");
// Quitar elementos
nombres.Remove("Ana");
foreach (var nombre in nombres)
{
	Console.WriteLine($"Hola {nombre}.");
}
// Acceder por índice
Console.WriteLine($"el primer elemento es {nombres[0]}.");
Console.WriteLine($"También están {nombres[1]} y {nombres[2]}.");
// Cantidad de elementos
Console.WriteLine($"En la lista hay {nombres.Count} personas.");
// Búsqueda de elementos
string persona = "Felipe";
var indice = nombres.IndexOf(persona);
if (indice == -1)
{
	Console.WriteLine($"{persona} no está.");
}
else
{
	Console.WriteLine($"{persona} tiene el índice {indice}.");
}
persona="Luis";
indice = nombres.IndexOf(persona);
if (indice == -1)
{
	Console.WriteLine($"{persona} no está.");
}
else
{
	Console.WriteLine($"{persona} tiene el índice {indice}.");
}
// Ordenar la lista
nombres.Sort();
foreach (var nombre in nombres)
{
	Console.WriteLine($"{nombre}.");
}