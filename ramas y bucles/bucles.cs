int contador = 0;
/*
Bucle while

Primero se comprueba la condición y luego se ejecuta el código.

Asegúrate de que en algún momento la condición sea falsa.
*/
while (contador < 10)
{
	Console.WriteLine($"El contador va por {contador}.");
	// Con ++ se incrementa un valor.
	contador++;
}
contador=0;
// do while primero ejecuta el código y luego comprueba la condición
do
{
	Console.WriteLine($"El contador va por {contador}.");
	contador++;
} while (contador < 10);