using System.ComponentModel.DataAnnotations;

namespace progrClase4.ViewModels;

public class PagoViewModel
{
    [Range(0.01, 1_000_000, ErrorMessage = "El monto debe ser mayor a cero.")]
    [Display(Name = "Monto a cobrar (Bs)")]
    public decimal MontoBs { get; set; } = 350.75m;

    [Required(ErrorMessage = "Indique una referencia.")]
    [Display(Name = "Referencia / glosa")]
    public string Referencia { get; set; } = "PED-2026-001";

    [Display(Name = "Banco")]
    public string Banco { get; set; } = "qr";

    public bool? Aprobado { get; set; }
    public string? Pasarela { get; set; }
    public string? Traduccion { get; set; }

    public List<DemostracionPago> Demostraciones { get; set; } = new();
}

public record DemostracionPago(string Banco, string Adaptador, string Traduccion, bool Aprobado);
