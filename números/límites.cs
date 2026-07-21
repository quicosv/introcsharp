int max = int.MaxValue;
int min= int.MinValue;
Console.WriteLine($"El rango de los enteros va de {min} a {max}.");
double maxdouble = double.MaxValue;
double mindouble = double.MinValue;
Console.WriteLine($"el rango de los double va de {mindouble} a {maxdouble}.");
decimal maxdecimal = decimal.MaxValue;
decimal mindecimal = decimal.MinValue;
Console.WriteLine($"el rango de los decimal va de {mindecimal} a {maxdecimal}.");
// Ejemplo de desbordamiento (superar el límite).
int prueba = max + 3;
Console.WriteLine($"Ejemplo de desbordamiento: {prueba}.");