namespace progrClase4.Patrones.Strategy;

/// <summary>10 % de descuento para compras al por mayor.</summary>
public class DescuentoMayorista : IDescuento
{
    public decimal Aplicar(decimal total) => Math.Round(total * 0.90m, 2);
}
