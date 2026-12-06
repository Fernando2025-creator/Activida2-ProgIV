namespace progrClase4.Patrones.FactoryMethod;

/// <summary>
/// Tercer producto concreto. Se agregó una subclase nueva y Cobrar quedó intacto.
/// </summary>
public class CajaNotaCredito : Caja
{
    protected override IComprobante Crear() => new NotaCredito();
}
