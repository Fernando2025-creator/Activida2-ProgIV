namespace progrClase4.Patrones.FactoryMethod;

public class CajaConNit : Caja
{
    protected override IComprobante Crear() => new Factura();
}
