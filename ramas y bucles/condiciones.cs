int a = 5;
int b = 3;
int c = 4;
// Condiciones simples
if (a + b > 10)
{
	Console.WriteLine("La respuesta es mayor que 10.");
}
else
{
	Console.WriteLine("La respuesta no es mayor que 10.");
}
// Condición compleja con y
if((a + b + c > 10) && (a > b))
{
	Console.WriteLine("La respuesta es mayor que 10.");
	Console.WriteLine("Y el primer número es mayor que el segundo.");
}
else
{
	Console.WriteLine("La respuesta no es mayor que 10.");
	Console.WriteLine("O el primer número no es mayor que el segundo.");
}
// Condición compleja con o
if((a + b + c > 10) || (a > b))
{
	Console.WriteLine("La respuesta es mayor que 10.");
	Console.WriteLine("O el primer número es mayor que el segundo.");
}
else
{
	Console.WriteLine("La respuesta no es mayor que 10.");
	Console.WriteLine("Y el primer número no es mayor que el segundo.");
}