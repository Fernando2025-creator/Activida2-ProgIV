namespace progrClase4.Patrones.Strategy;

/// <summary>
/// Context del patrón Strategy: recibe la regla desde fuera y solo la ejecuta.
/// No contiene ningún if por tipo de cliente.
/// </summary>
public class Venta
{
    private readonly IDescuento _descuento;

    public Venta(IDescuento descuento) => _descuento = descuento;

    public decimal Total(decimal subtotal) => _descuento.Aplicar(subtotal);
}
