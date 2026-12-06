using Microsoft.AspNetCore.Mvc;
using progrClase4.Patrones.Strategy;
using progrClase4.ViewModels;

namespace progrClase4.Controllers;

public class DescuentosController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var model = new DescuentoViewModel();
        model.Demostraciones = GenerarDemostraciones(model.Subtotal);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(DescuentoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Demostraciones = GenerarDemostraciones(model.Subtotal);
            return View(model);
        }

        var (estrategia, nombre) = SeleccionarEstrategia(model.TipoCliente);

        // Venta recibe la estrategia desde fuera y solo la ejecuta.
        // No hay ningún if por tipo de cliente dentro de Venta.
        var venta = new Patrones.Strategy.Venta(estrategia);
        var total = venta.Total(model.Subtotal);

        model.TotalFinal = total;
        model.Ahorro = model.Subtotal - total;
        model.Estrategia = nombre;
        model.Demostraciones = GenerarDemostraciones(model.Subtotal);

        return View(model);
    }

    private static (IDescuento Estrategia, string Nombre) SeleccionarEstrategia(string tipoCliente) =>
        tipoCliente switch
        {
            "frecuente" => (new DescuentoClienteFrecuente(), "Descuento cliente frecuente (5 %)"),
            "promocion" => (new DescuentoPromocion(), "Descuento por promoción (15 %)"),
            "empleado" => (new DescuentoEmpleado(), "Descuento de empleado (20 %)"),
            "mayorista" => (new DescuentoMayorista(), "Descuento mayorista (10 %)"),
            _ => (new SinDescuento(), "Sin descuento (0 %)")
        };

    private static List<DemostracionDescuento> GenerarDemostraciones(decimal subtotal)
    {
        (string Tipo, string Nombre, IDescuento Descuento)[] opciones =
        [
            ("Sin descuento", "SinDescuento", new SinDescuento()),
            ("Frecuente", "DescuentoClienteFrecuente", new DescuentoClienteFrecuente()),
            ("Mayorista", "DescuentoMayorista", new DescuentoMayorista()),
            ("Promoción", "DescuentoPromocion", new DescuentoPromocion()),
            ("Empleado", "DescuentoEmpleado", new DescuentoEmpleado())
        ];

        return opciones.Select(opcion =>
        {
            var venta = new Patrones.Strategy.Venta(opcion.Descuento);
            var total = venta.Total(subtotal);
            return new DemostracionDescuento(opcion.Tipo, opcion.Nombre, total, subtotal - total);
        }).ToList();
    }
}
