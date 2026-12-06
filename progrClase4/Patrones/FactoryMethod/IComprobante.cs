namespace progrClase4.Patrones.FactoryMethod;

/// <summary>
/// Producto del patrón Factory Method: todo comprobante sabe emitirse
/// a partir de una venta, sin importar su formato concreto.
/// </summary>
public interface IComprobante
{
    string Emitir(Venta v);
}
