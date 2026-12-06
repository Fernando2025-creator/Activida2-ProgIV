namespace progrClase4.Patrones.Adapter;

/// <summary>
/// Adaptee: biblioteca externa del banco. Trabaja con centavos (long)
/// y devuelve un código entero (0 = aprobado). No se puede modificar.
/// </summary>
public class BancoQrSdk
{
    public int GenerarCobro(long centavos, string glosa)
    {
        if (centavos <= 0) return 100;
        if (string.IsNullOrWhiteSpace(glosa)) return 101;
        if (glosa.Contains("RECHAZO", StringComparison.OrdinalIgnoreCase)) return 42;
        return 0;
    }
}
