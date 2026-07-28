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
foreach (var movimiento in DeterminarTipoDeAnotacion(anotaciones))
{
	saldoInicial += movimiento switch
	{
		Ingreso i => i.cantidad,
		Gasto g => -g.cantidad,
		_ => 0.0, // Cualquier valor que no coincida con los anteriores
	};
	Console.WriteLine($"{movimiento}.");
	Console.WriteLine($"Ahora el saldo es {saldoInicial}.");
}
static IEnumerable<object?> DeterminarTipoDeAnotacion(string entrada)
{
	var lector = new StringReader(entrada);
	string? linea;
	while ((linea = lector.ReadLine()) is not null)
	{
		string[] partes = linea.Split(",");
		string? tipoDeMovimiento = partes[0]?.Trim();
		if(double.TryParse(partes[1].Trim(), out double cantidad))
		{
			if(tipoDeMovimiento?.ToLower() is "ingreso")
			{
				// Se añade el ingreso aprovechando el registro
				yield return new Ingreso(cantidad,partes[2]);
			}
			else if(tipoDeMovimiento?.ToLower() is "gasto")
			{
				// Es de tipo gasto
				yield return new Gasto(cantidad,partes[2]);
			}
		}
	}
}
// Con un enum representamos los tipos de valores que puede tener el movimiento.
public enum TipoDeMovimiento
{
	Ingreso,
	Gasto,
	Invalido
}
// Creamos el tipo ingreso
public record Ingreso(double cantidad, string descripcion);
// Creamos el tipo gasto
public record Gasto(double cantidad, string descripcion);