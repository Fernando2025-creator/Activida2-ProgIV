namespace progrClase4.Patrones.Adapter;

/// <summary>
/// Adapter del Banco QR: implementa la interfaz del sistema y traduce
/// bolivianos a centavos y el código entero a bool.
/// </summary>
public class BancoQrAdapter : IPasarelaPago
{
    private readonly BancoQrSdk _sdk = new();

    public long UltimosCentavos { get; private set; }
    public int UltimoCodigo { get; private set; }
    public string UltimaTraduccion { get; private set; } = string.Empty;

    public bool Cobrar(decimal montoBs, string referencia)
    {
        UltimosCentavos = (long)Math.Round(montoBs * 100m, MidpointRounding.AwayFromZero);
        UltimoCodigo = _sdk.GenerarCobro(UltimosCentavos, referencia);

        var aprobado = UltimoCodigo == 0;
        UltimaTraduccion =
            $"Entrada: {montoBs:N2} Bs / \"{referencia}\" → " +
            $"llamada: GenerarCobro({UltimosCentavos}, \"{referencia}\") → " +
            $"código {UltimoCodigo} → {aprobado}";

        return aprobado;
    }
}
