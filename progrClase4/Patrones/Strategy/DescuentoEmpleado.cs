namespace progrClase4.Patrones.Strategy;

/// <summary>20 % de descuento para empleados de la empresa.</summary>
public class DescuentoEmpleado : IDescuento
{
    public decimal Aplicar(decimal total) => Math.Round(total * 0.80m, 2);
}
