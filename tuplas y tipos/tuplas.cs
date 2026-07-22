using System.Runtime.CompilerServices;

var pt = (X: 1, Y: 2);
var pendiente = (double)pt.Y/(double)pt.X;
Console.WriteLine($"Una línea del origen al punto {pt} tiene una pendiente de {pendiente}.");