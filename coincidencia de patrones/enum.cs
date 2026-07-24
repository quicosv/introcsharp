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
public enum TipoDeMovimiento
{
	Ingreso,
	Gasto,
	Invalido
}