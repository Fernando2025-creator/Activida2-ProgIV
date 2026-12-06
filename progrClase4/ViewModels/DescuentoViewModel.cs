using System.ComponentModel.DataAnnotations;

namespace progrClase4.ViewModels;

public class DescuentoViewModel
{
    [Range(0.01, 1_000_000, ErrorMessage = "El subtotal debe ser mayor a cero.")]
    [Display(Name = "Subtotal (Bs)")]
    public decimal Subtotal { get; set; } = 1000m;

    [Display(Name = "Tipo de cliente")]
    public string TipoCliente { get; set; } = "mayorista";

    public decimal? TotalFinal { get; set; }
    public decimal? Ahorro { get; set; }
    public string? Estrategia { get; set; }

    public List<DemostracionDescuento> Demostraciones { get; set; } = new();
}

public record DemostracionDescuento(string Tipo, string Estrategia, decimal Total, decimal Ahorro);
