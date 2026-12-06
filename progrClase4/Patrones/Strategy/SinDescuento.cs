namespace progrClase4.Patrones.Strategy;

public class SinDescuento : IDescuento
{
    public decimal Aplicar(decimal total) => total;
}
