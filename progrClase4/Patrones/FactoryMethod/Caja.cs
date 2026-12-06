namespace progrClase4.Patrones.FactoryMethod;

/// <summary>
/// Creator del patrón Factory Method. Define el algoritmo de cobro
/// en términos del producto abstracto y delega la creación a las subclases.
/// </summary>
public abstract class Caja
{
    protected abstract IComprobante Crear();

    public string Cobrar(Venta v)
    {
        var comprobante = Crear();
        ComprobanteGenerado = comprobante.GetType().Name;
        return comprobante.Emitir(v);
    }

    /// <summary>Solo para mostrar en la demostración qué producto creó la fábrica.</summary>
    public string ComprobanteGenerado { get; private set; } = string.Empty;
}
