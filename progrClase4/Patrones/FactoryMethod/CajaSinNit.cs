namespace progrClase4.Patrones.FactoryMethod;

public class CajaSinNit : Caja
{
    protected override IComprobante Crear() => new Recibo();
}
