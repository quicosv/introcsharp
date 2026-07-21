int max = int.MaxValue;
int min= int.MinValue;
Console.WriteLine($"El rango de los enteros va de {min} a {max}.");
// Ejemplo de desbordamiento (superar el límite).
int prueba = max + 3;
Console.WriteLine(prueba);