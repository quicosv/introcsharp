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
foreach (var movimiento in ListaDeMovimientos(anotaciones))
{
	saldoInicial += movimiento switch
	{
		(TipoDeMovimiento.Ingreso, var cantidad) => cantidad,
		(TipoDeMovimiento.Gasto, var cantidad) => -cantidad,
		_ => 0.0, // Cualquier valor que no coincida con los anteriores
	};
	Console.WriteLine($"He encontrado un {movimiento.tipo} de {movimiento.cantidad}.");
	Console.WriteLine($"Ahora el saldo es {saldoInicial}.");
}
/*
Estamos creando un método. La sintaxis de los métodos es:

LoQueDevuelve NombreDelMétodo(parámetros) {
Instrucciones
}

Por lo tanto, aquí el método se llama ListaDeMovimientos y recibe una cadena.

La palabra static significa que no queremos crear un objeto para usarlo.

IEnumerable significa que nos gustaría recorrer lo que devuelva con un bucle.

El menor que y el mayor que es para indicar el tipo (como en las listas) y lo de dentro es una tupla con el tipo de movimiento (el enum que viene luego) y la cantidad.
*/
static IEnumerable<(TipoDeMovimiento tipo, double cantidad)> ListaDeMovimientos(string entrada)
{
	var lector = new StringReader(entrada);
	string? linea;
	while ((linea = lector.ReadLine()) is not null)
	{
		string[] partes = linea.Split(",");
		string? categoria = partes[0].Trim();
		if(double.TryParse(partes[1].Trim(), out double cantidad))
		{
			if(categoria.ToLower() is "ingreso")
			{
				/*
				Si solo ponemos return, devolvería el valor y terminaría con la funicón.
				Al poner yield le decimos que devuelva ese valor a la lista de valores y que siga ejecutando la función.
				*/
				yield return (TipoDeMovimiento.Ingreso,cantidad);
			}
			else if(categoria.ToLower() is "gasto")
			{
				yield return (TipoDeMovimiento.Gasto,cantidad);
			}
			else
			{
				yield return (TipoDeMovimiento.Invalido,0.0);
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