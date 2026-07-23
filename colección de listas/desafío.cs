// Escribir los primeros 20 números de Fibonacci
List<int> fibonacci = [1,1];
int ultimo=0;
int penultimo=0;
while (fibonacci.Count<20)
{
	ultimo=fibonacci[fibonacci.Count-1];
	penultimo=fibonacci[fibonacci.Count-2];
	fibonacci.Add(ultimo+penultimo);
}
foreach (var numero in fibonacci)
{
	Console.WriteLine($"{numero}.");
}