namespace progrClase4.Patrones.Adapter;

/// <summary>
/// Segunda biblioteca externa con otra interfaz: recibe un double
/// y devuelve una cadena. Sirve para demostrar que cambiar de banco
/// solo requiere un adaptador nuevo.
/// </summary>
public class BancoTransferenciaSdk
{
    public string Transferir(double monto, string referencia)
    {
        if (monto <= 0) return "RECHAZADO";
        if (string.IsNullOrWhiteSpace(referencia)) return "RECHAZADO";
        if (referencia.Contains("RECHAZO", StringComparison.OrdinalIgnoreCase)) return "RECHAZADO";
        return "APROBADO";
    }
}
