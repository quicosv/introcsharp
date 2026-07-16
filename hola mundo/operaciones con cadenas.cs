// Operaciones con cadenas de caracteres
string primerNombre="paula";
string segundoNombre="Sandra";
/*
Con la propiedad Length se ve la longitud de una cadena.

Aprovecharemos que la operación se puede poner directamente en la interpolación.
*/
Console.WriteLine($"{primerNombre} tiene {primerNombre.Length} letras.");
Console.WriteLine($"{segundoNombre} tiene {segundoNombre.Length} letras.");
// Eliminar espacios
string saludo="    Hola mundo.     ";
// Los métodos con cadenas devuelven cadenas nuevas y no cambian la original.
Console.WriteLine($"[{saludo}]");
// Sin espacios a la izquierda
string sinEspacios=saludo.TrimStart();
Console.WriteLine($"[{sinEspacios}]");
// Sin espacios a la derecha
sinEspacios=saludo.TrimEnd();
Console.WriteLine($"[{sinEspacios}]");
// Sin espacios ni al principio ni al final
sinEspacios=saludo.Trim();
Console.WriteLine($"[{sinEspacios}]");
/* 
Buscar y reemplazar

Se usa el método replace(búsqueda,sustitución)
*/
sinEspacios=sinEspacios.Replace("Hola","Saludos");
Console.WriteLine(sinEspacios);
// Convertir a mayúsculas
Console.WriteLine(sinEspacios.ToUpper());
// Convertir a minúsculas
Console.WriteLine(sinEspacios.ToLower());
// Buscar (sin reemplazar)
string principio="en un lugar de la Mancha";
Console.WriteLine(principio.Contains("lugar")); // Ture
Console.WriteLine(principio.Contains("sitio")); // False
/*
Con StartsWith se busca al principio de la cadena.

Con EndsWith se busca al final de una cadnea.

Ejemplo en el desafío.
*/