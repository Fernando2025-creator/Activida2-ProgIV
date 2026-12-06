using Microsoft.AspNetCore.Mvc;
using progrClase4.Patrones.Adapter;
using progrClase4.ViewModels;

namespace progrClase4.Controllers;

public class PagosController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var model = new PagoViewModel();
        model.Demostraciones = GenerarDemostraciones(model.MontoBs, model.Referencia);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(PagoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Demostraciones = GenerarDemostraciones(model.MontoBs, model.Referencia);
            return View(model);
        }

        // El controlador solo conoce IPasarelaPago. El adaptador elegido
        // es el único que sabe cómo hablar con el SDK del banco.
        IPasarelaPago pasarela = model.Banco switch
        {
            "transferencia" => new BancoTransferenciaAdapter(),
            _ => new BancoQrAdapter()
        };

        model.Aprobado = pasarela.Cobrar(model.MontoBs, model.Referencia);
        model.Pasarela = pasarela.GetType().Name;
        model.Traduccion = pasarela switch
        {
            BancoQrAdapter qr => qr.UltimaTraduccion,
            BancoTransferenciaAdapter transferencia => transferencia.UltimaTraduccion,
            _ => string.Empty
        };
        model.Demostraciones = GenerarDemostraciones(model.MontoBs, model.Referencia);

        return View(model);
    }

    private static List<DemostracionPago> GenerarDemostraciones(decimal montoBs, string referencia)
    {
        var resultados = new List<DemostracionPago>();

        var qr = new BancoQrAdapter();
        var aprobadoQr = qr.Cobrar(montoBs, referencia);
        resultados.Add(new DemostracionPago("Banco QR", nameof(BancoQrAdapter), qr.UltimaTraduccion, aprobadoQr));

        var transferencia = new BancoTransferenciaAdapter();
        var aprobadoTransferencia = transferencia.Cobrar(montoBs, referencia);
        resultados.Add(new DemostracionPago("Banco Transferencia", nameof(BancoTransferenciaAdapter), transferencia.UltimaTraduccion, aprobadoTransferencia));

        return resultados;
    }
}
