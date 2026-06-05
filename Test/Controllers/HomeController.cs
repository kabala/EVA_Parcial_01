using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Test.Data;
using Test.Models;
using Test.ViewModels;

namespace Test.Controllers
{
    public class HomeController : Controller
    {
        private readonly ReservaRepository _reservaRepository;

        public HomeController(ReservaRepository reservaRepository)
        {
            _reservaRepository = reservaRepository;
        }

        public async Task<IActionResult> Index()
        {
            return View(await ConstruirViewModelAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearEvento(CrearEventoInput nuevoEvento)
        {
            if (!ModelState.IsValid)
            {
                var invalidModel = await ConstruirViewModelAsync();
                invalidModel.NuevoEvento = nuevoEvento;
                return View("Index", invalidModel);
            }

            await _reservaRepository.InsertarEventoAsync(new Evento
            {
                Nombre = nuevoEvento.Nombre.Trim(),
                Descripcion = nuevoEvento.Descripcion.Trim(),
                Fecha = nuevoEvento.Fecha!.Value,
                Ubicacion = nuevoEvento.Ubicacion.Trim()
            });

            TempData["MensajeExito"] = "Evento creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearCliente(CrearClienteInput nuevoCliente)
        {
            if (!ModelState.IsValid)
            {
                var invalidModel = await ConstruirViewModelAsync();
                invalidModel.NuevoCliente = nuevoCliente;
                return View("Index", invalidModel);
            }

            await _reservaRepository.InsertarClienteAsync(new Cliente
            {
                Nombre = nuevoCliente.Nombre.Trim(),
                Apellido = nuevoCliente.Apellido.Trim(),
                Email = nuevoCliente.Email.Trim(),
                Telefono = nuevoCliente.Telefono.Trim()
            });

            TempData["MensajeExito"] = "Cliente creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearReservacion(CrearReservacionInput nuevaReservacion)
        {
            if (!ModelState.IsValid)
            {
                var invalidModel = await ConstruirViewModelAsync();
                invalidModel.NuevaReservacion = nuevaReservacion;
                return View("Index", invalidModel);
            }

            await _reservaRepository.InsertarReservacionAsync(
                nuevaReservacion.EventoId,
                nuevaReservacion.ClienteId,
                nuevaReservacion.CantidadPersonas);

            TempData["MensajeExito"] = "Reservación creada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private async Task<SistemaReservacionViewModel> ConstruirViewModelAsync()
        {
            return new SistemaReservacionViewModel
            {
                Eventos = await _reservaRepository.ObtenerEventosAsync(),
                Clientes = await _reservaRepository.ObtenerClientesAsync(),
                Reservaciones = await _reservaRepository.ObtenerReservacionesAsync(),
                MensajeExito = TempData["MensajeExito"] as string,
                MensajeError = TempData["MensajeError"] as string
            };
        }
    }
}
