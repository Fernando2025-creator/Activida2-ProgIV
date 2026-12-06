namespace progrClase4.Patrones.FactoryMethod;

public class Factura : IComprobante
{
    public string Emitir(Venta v) =>
        $"""
        ============================================
                       FACTURA
        ============================================
        Cliente : {v.Cliente}
        NIT     : {v.Nit}
        --------------------------------------------
        Subtotal : Bs {v.Subtotal,10:N2}
        IVA 13%  : Bs {v.Iva,10:N2}
        --------------------------------------------
        TOTAL    : Bs {v.Total,10:N2}
        ============================================
        Documento válido para crédito fiscal.
        """;
}
