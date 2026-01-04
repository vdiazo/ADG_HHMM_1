using System.Diagnostics;
using System.Reflection;
using APP.AppDomain.Interfaces.Services;
using APP.AppDomain.Utils;
using APP.AppWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APP.AppWeb.Controllers
{
    [AllowAnonymous]
    public class PublicoController : Controller
    {

        private readonly ILogger<HomeController> _logger;

        private IClienteService _clienteService;
        private IBaaNService _baanService;
      

        public PublicoController(
            ILogger<HomeController> logger,
            IClienteService clienteService,
            IBaaNService baaNService)
              {
                _logger = logger;
                _clienteService = clienteService;
                _baanService = baaNService;
              }

        public async Task<IActionResult> Index()
        {

            _logger.LogInformation("Acceso a la página de inicio.");    

            //var lista = await  _clienteService.Listar();

            //var cliente = _baanService.ObtenerCliente("253113");

            return View();
        }

        public async Task<IActionResult> Manuales()
        {
            ManualesView model = new();

            //model.ListaManuales = await _tablaService.ListarManualesUsuario();
            model.AppDomainUrl = HttpContext.Request.Scheme + "://" + HttpContext.Request.Host.Value;

            return View(model);
        }
        

    }
}
