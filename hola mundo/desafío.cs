/*
Enunciado

Tenemos el texto: Tú dices adiós y yo digo hola.

Verificar lo siguiente:

Que empieza conn Tú (debe dar verdadero).
Que termina con hola (debe dar verdadero)
Que empieza con adiós (debe dar falso)
Que termina con adiós (debe dar falso)
*/
string texto="Tú dices adiós y yo digo hola.";
Console.WriteLine(texto.StartsWith("Tú"));
Console.WriteLine(texto.EndsWith("hola."));
Console.WriteLine(texto.StartsWith("adiós"));
Console.WriteLine(texto.EndsWith("adiós"));