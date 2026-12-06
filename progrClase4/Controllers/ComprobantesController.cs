using Microsoft.AspNetCore.Mvc;
using progrClase4.Patrones.FactoryMethod;
using progrClase4.ViewModels;

namespace progrClase4.Controllers;

public class ComprobantesController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var model = new ComprobanteViewModel();
        model.Demostraciones = GenerarDemostraciones(CrearVenta(model));
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(ComprobanteViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Demostraciones = GenerarDemostraciones(CrearVenta(model));
            return View(model);
        }

        var venta = CrearVenta(model);

        // El controlador elige una subclase de Caja, pero Cobrar no conoce
        // el comprobante concreto: lo resuelve el método fábrica Crear().
        Caja caja = model.TipoCaja switch
        {
            "sin-nit" => new CajaSinNit(),
            "nota-credito" => new CajaNotaCredito(),
            _ => new CajaConNit()
        };

        model.Resultado = caja.Cobrar(venta);
        model.CajaUtilizada = caja.GetType().Name;
        model.ComprobanteGenerado = caja.ComprobanteGenerado;
        model.Demostraciones = GenerarDemostraciones(venta);

        return View(model);
    }

    private static Venta CrearVenta(ComprobanteViewModel model) => new()
    {
        Cliente = model.Cliente,
        Nit = string.IsNullOrWhiteSpace(model.Nit) ? "—" : model.Nit,
        Subtotal = model.Monto
    };

    private static List<DemostracionComprobante> GenerarDemostraciones(Venta venta)
    {
        Caja[] cajas = [new CajaConNit(), new CajaSinNit(), new CajaNotaCredito()];

        return cajas.Select(caja =>
        {
            var texto = caja.Cobrar(venta);
            return new DemostracionComprobante(
                caja.GetType().Name,
                caja.ComprobanteGenerado,
                texto);
        }).ToList();
    }
}
