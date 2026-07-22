// Las tuplas solo almacenan valores. Los registros añaden comportamiento.
Punto pt1 = new Punto(1,1);
// La copia funciona igual que en las tuplas.
var pt2 = pt1 with {Y=10};
Console.WriteLine($"Tenemos dos puntos: {pt1} y {pt2}.");
double resultado = pt2.Pendiente();
Console.WriteLine($"La pendiente de {pt2} es {resultado}.");
// La línea en la que se declara el tipo va al final
public record Punto(int X, int Y)
{
	public double Pendiente() => (double)Y/(double)X;
}