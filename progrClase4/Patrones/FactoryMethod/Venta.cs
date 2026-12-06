namespace progrClase4.Patrones.FactoryMethod;

public class Venta
{
    public string Cliente { get; init; } = string.Empty;
    public string Nit { get; init; } = string.Empty;
    public decimal Subtotal { get; init; }

    public decimal Iva => Math.Round(Subtotal * 0.13m, 2);
    public decimal Total => Subtotal + Iva;
}
