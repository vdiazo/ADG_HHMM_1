using APP.AppDomain.DTOs;
using APP.AppDomain.Interfaces.Services;
using APP.AppDomain.Utils;
using APP.AppWeb.Models.Corporativo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text.Json;

namespace APP.AppWeb.Controllers
{
    [Authorize]
    public class CorporativoListaController : Controller
    {
        private readonly ILogger<CorporativoListaController> _logger;
        private readonly IExpedienteService _expedienteService;
        private readonly ISedeService _sedeService;
        private readonly ITablaDetalleService _tablaDetalleService;
        private readonly IIafaService _iafaService;
        private readonly IUsuarioService _usuarioService;

        public CorporativoListaController(
            ILogger<CorporativoListaController> logger,
            IExpedienteService expedienteService,
            ISedeService sedeService,
            ITablaDetalleService tablaDetalleService,
            IIafaService iafaService,
            IUsuarioService usuarioService)

        {
            _logger = logger;
            _expedienteService = expedienteService;
            _sedeService = sedeService;
            _tablaDetalleService = tablaDetalleService;
            _iafaService = iafaService;
            _usuarioService = usuarioService;
        }

        public async Task<IActionResult> Produccion()
        {
            CorporativoListaViewModel model = new();

            model.UsuarioActual = HttpContext.User.Identity.Name.ToUpper();
            model.IdUsuarioActual = Convert.ToInt32(User?.FindFirst("IdUsuario")?.Value ?? "0");

            return View(model);
        }


        public async Task<IActionResult> DetalleProduccion(string id)
        {
            string usuarioActual = HttpContext.User.Identity.Name;

            CorporativoDetalleViewModel model = new();
            ViewBag.AppDomainUrl = HttpContext.Request.Scheme + "://" + HttpContext.Request.Host.Value;

            ViewBag.Id = id;

            return View(model);

        }



        public async Task<IActionResult> Liquidacion()
        {
            CorporativoListaViewModel model = new();

            model.UsuarioActual = HttpContext.User.Identity.Name.ToUpper();
            model.IdUsuarioActual = Convert.ToInt32(User?.FindFirst("IdUsuario")?.Value ?? "0");

            return View(model);
        }

        public async Task<IActionResult> DetalleLiquidacion(string id)
        {
            string usuarioActual = HttpContext.User.Identity.Name;

            CorporativoDetalleViewModel model = new();

            ViewBag.Id = id;

            return View(model);

        }



        public async Task<IActionResult> OrdenPago()
        {
            CorporativoListaViewModel model = new();

            model.UsuarioActual = HttpContext.User.Identity.Name.ToUpper();
            model.IdUsuarioActual = Convert.ToInt32(User?.FindFirst("IdUsuario")?.Value ?? "0");

            return View(model);
        }

        public async Task<IActionResult> DetalleOP(string id)
        {
            string usuarioActual = HttpContext.User.Identity.Name;

            try
            {
                CorporativoDetalleViewModel model = new();

                ViewBag.Id = id;
                ViewBag.AppDomainUrl = HttpContext.Request.Scheme + "://" + HttpContext.Request.Host.Value;

                return View(model);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());

                TempData["APP_RESPONSE"] = "E";
                TempData["APP_MESSAGE"] = ex.Message;
                return RedirectToAction("Index", "CorporativoLista");
            }

        }

        public async Task<IActionResult> AprobacionOrdenPago()
        {
            CorporativoListaViewModel model = new();

            model.UsuarioActual = HttpContext.User.Identity.Name.ToUpper();
            model.IdUsuarioActual = Convert.ToInt32(User?.FindFirst("IdUsuario")?.Value ?? "0");

            return View(model);
        }

        public async Task<IActionResult> PagarOrdenPago()
        {
            CorporativoListaViewModel model = new();

            model.UsuarioActual = HttpContext.User.Identity.Name.ToUpper();
            model.IdUsuarioActual = Convert.ToInt32(User?.FindFirst("IdUsuario")?.Value ?? "0");

            return View(model);
        }


    }
}
