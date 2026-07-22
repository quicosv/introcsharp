// Suma todos los números del 1 al 20 que sean divisibles entre 3.
int suma=0;
for (int i = 1; i < 20; i++)
{
	if (i % 3 == 0)
	{
		suma=suma+i;
	}
}
Console.WriteLine($"La suma da {suma}.");