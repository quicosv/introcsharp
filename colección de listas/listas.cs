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