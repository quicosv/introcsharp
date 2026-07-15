/* 
En las variablles se guarda información.

Para crear una variable se pone el nombre, el tipo, un igual y el valor.
*/
string unAmigo="Arturo";
// Se imprime la variable
Console.WriteLine(unAmigo);
// Se puede cambiar el valor de las variables
unAmigo="Ricardo";
// Se imprime la variable
Console.WriteLine(unAmigo);
/* 
Dos formas de combinar texto y variables en un mensaje.

Una se llama concatenación y se usa con el signo más.
*/
Console.WriteLine("Hola "+unAmigo+".");
/* 
La otra se llama interpolación de cadenas.

Hay que poner un dólar antes de las comillas.

Dentro del texto entre comillas va la variable entre llaves.
*/
Console.WriteLine($"Hola {unAmigo}.");
// Podemos hacer interpolación con tantas variables como queramos
string otroAmigo="Jaime";
Console.WriteLine($"En mi pandilla están {unAmigo} y {otroAmigo}.");