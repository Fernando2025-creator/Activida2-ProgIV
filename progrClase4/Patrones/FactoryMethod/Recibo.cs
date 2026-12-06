namespace progrClase4.Patrones.FactoryMethod;

public class Recibo : IComprobante
{
    public string Emitir(Venta v) =>
        $"""
        ============================================
                       RECIBO
        ============================================
        Recibimos de : {v.Cliente}
        Monto total  : Bs {v.Total:N2}
        --------------------------------------------
        Gracias por su compra.
        ============================================
        """;
}
