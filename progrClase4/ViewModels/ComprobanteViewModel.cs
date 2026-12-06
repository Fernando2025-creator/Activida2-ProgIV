using System.ComponentModel.DataAnnotations;

namespace progrClase4.ViewModels;

public class ComprobanteViewModel
{
    [Required(ErrorMessage = "Indique el nombre del cliente.")]
    [Display(Name = "Cliente")]
    public string Cliente { get; set; } = "María Pérez";

    [Display(Name = "NIT")]
    public string Nit { get; set; } = "1234567";

    [Range(0.01, 1_000_000, ErrorMessage = "El monto debe ser mayor a cero.")]
    [Display(Name = "Monto de la venta (Bs)")]
    public decimal Monto { get; set; } = 250m;

    [Display(Name = "Comprobante")]
    public string TipoCaja { get; set; } = "con-nit";

    public string? Resultado { get; set; }
    public string? CajaUtilizada { get; set; }
    public string? ComprobanteGenerado { get; set; }

    public List<DemostracionComprobante> Demostraciones { get; set; } = new();
}

public record DemostracionComprobante(string Caja, string Comprobante, string Texto);
