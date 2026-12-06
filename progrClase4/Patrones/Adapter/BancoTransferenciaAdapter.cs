namespace progrClase4.Patrones.Adapter;

/// <summary>
/// Adaptador alternativo: traduce decimal a double y la cadena del banco a bool.
/// El controlador no cambia; solo se elige otro objeto IPasarelaPago.
/// </summary>
public class BancoTransferenciaAdapter : IPasarelaPago
{
    private readonly BancoTransferenciaSdk _sdk = new();

    public string UltimaTraduccion { get; private set; } = string.Empty;

    public bool Cobrar(decimal montoBs, string referencia)
    {
        var respuesta = _sdk.Transferir((double)montoBs, referencia);
        var aprobado = respuesta == "APROBADO";

        UltimaTraduccion =
            $"Entrada: {montoBs:N2} Bs / \"{referencia}\" → " +
            $"llamada: Transferir({(double)montoBs:N2}, \"{referencia}\") → " +
            $"respuesta \"{respuesta}\" → {aprobado}";

        return aprobado;
    }
}
