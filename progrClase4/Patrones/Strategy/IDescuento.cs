namespace progrClase4.Patrones.Strategy;

/// <summary>
/// Strategy: contrato común para todas las reglas de descuento.
/// </summary>
public interface IDescuento
{
    decimal Aplicar(decimal total);
}
