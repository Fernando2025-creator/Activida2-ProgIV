namespace progrClase4.Patrones.Strategy;

/// <summary>15 % de descuento para una promoción de temporada.</summary>
public class DescuentoPromocion : IDescuento
{
    public decimal Aplicar(decimal total) => Math.Round(total * 0.85m, 2);
}
