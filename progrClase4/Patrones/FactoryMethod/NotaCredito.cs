namespace progrClase4.Patrones.FactoryMethod;

/// <summary>
/// Comprobante agregado después, sin tocar Cobrar ni los productos existentes.
/// Es la prueba de que el Factory Method cumple el principio abierto/cerrado.
/// </summary>
public class NotaCredito : IComprobante
{
    public string Emitir(Venta v) =>
        $"""
        ============================================
                    NOTA DE CRÉDITO
        ============================================
        Cliente : {v.Cliente}
        NIT     : {v.Nit}
        Importe : Bs {v.Total:N2}
        --------------------------------------------
        Se acredita el importe indicado a favor del
        cliente. Documento de devolución.
        ============================================
        """;
}
