string anotaciones = """
ingreso,10000,Saldo inicial.
ingreso,500,Ingreso regular
gasto,1000,Alquiler.
ingreso,2000,Trabajo por cuenta propia.
gasto,300,Comida.
ingreso,700,Regalo de un amigo.
gasto,150,facturas.
ingreso,1200,Devolución Hacienda.
gasto,500,Coche.
ingreso,400,Reembolso
gasto,250,Cena.
ingreso,3000,Bonus.
gasto,800,Hipoteca.
ingreso,600,Dividendos.
gasto,100,Suscripciones.
ingreso,1500,Otras actividades.
gasto,200,Gasolina.
ingreso,900,Devoluciones.
gasto,350,Compras.
ingreso,2500,Proyectos.
gasto,400,Entretenimiento.
""";
double saldoInicial = 0.0;
var lector = new StringReader(anotaciones);
// ? significa que puede se rnulo.
string? linea;
while ((linea = lector.ReadLine()) is not null)
{
	if (string.IsNullOrWhiteSpace(linea)) continue;
	// Separamos por comas y quitmlos los espacios
	string[] partes = linea.Split(",");
	string? tipo = partes[0]?.Trim();
	/*
	TryParse sirve para convertir una cadena a un número.

	Recibe dos parámetros.

	El primero es la cadena que queremos convertir.

	el segundo es out y la variable a la que queremos convertirlo (tipo y nombre).

	Devuelve ture o false según si lo ha convertido o no.
	*/
	if (double.TryParse(partes[1].Trim(), out double cantidad))
	{
		// Con is comprobamos si es ingreso o gasto.
		if (tipo?.ToLower() is "ingreso") saldoInicial += cantidad;
		if (tipo?.ToLower() is "gasto") saldoInicial -= cantidad;
		Console.WriteLine(linea.Trim());
		Console.WriteLine($"Ahora el saldo es {saldoInicial}.");
	}
}