/*
Una tupla es un conjunto ordenado de valores con una longitud.

Cada elemento de la tupla tiene un tipo y un nombre.
*/
var pt = (X: 1, Y: 2);
var pendiente = (double)pt.Y/(double)pt.X;
Console.WriteLine($"Una línea del origen al punto {pt} tiene una pendiente de {pendiente}.");
// Modificar elementos del la tupla
pt.X=pt.X+5;
Console.WriteLine($"el nuevo punto es {pt}.");
// Crear otra tupla a partir de esta
var pt2 = pt with {Y=10};
Console.WriteLine($"El punto 'pt2' está en {pt2}.");