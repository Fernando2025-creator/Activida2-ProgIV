namespace progrClase4.Patrones.Strategy;

/// <summary>5 % de descuento para clientes frecuentes.</summary>
public class DescuentoClienteFrecuente : IDescuento
{
    public decimal Aplicar(decimal total) => Math.Round(total * 0.95m, 2);
}
