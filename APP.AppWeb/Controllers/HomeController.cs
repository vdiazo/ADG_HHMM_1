using System.Diagnostics;
using System.Reflection;
using APP.AppDomain.Interfaces.Services;
using APP.AppDomain.Utils;
using APP.AppWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APP.AppWeb.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;

        private IClienteService _clienteService;
        private IBaaNService _baanService;
        private IUsuarioService _usuarioService;


        public HomeController(
            ILogger<HomeController> logger,
            IClienteService clienteService,
            IBaaNService baaNService,
            IUsuarioService usuarioService)
        {
            _logger = logger;
            _clienteService = clienteService;
            _baanService = baaNService;
            _usuarioService = usuarioService;
        }

        public async Task<IActionResult> Index()
        {

            _logger.LogInformation("Acceso a la página de inicio.");    

            //var lista = await  _clienteService.Listar();

            //var cliente = _baanService.ObtenerCliente("253113");

            return View();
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
        //DM-27.04.2025
        public async Task<IActionResult> MisDatos() 
        {
            string usuarioActual = HttpContext.User.Identity.Name;

            UsuarioView model = new();
            model.Usuario = await this._usuarioService.ObtenerPorLogin(usuarioActual);

            model.UsuarioCambiarContrasena = new();
            model.UsuarioCambiarContrasena.IdUsuario = model.Usuario.IdUsuario;

            return View(model);
        }

        //DM-27.04.2025
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarDatos(UsuarioView data)
        {
            string usuarioActual = HttpContext.User.Identity.Name;
            var idUsuario = data.Usuario.IdUsuario;
            var nombre = data.Usuario.Nombre;
            var email = data.Usuario.Email ?? "";
            var telefono1 = data.Usuario.Telefono1 ?? "";
            var telefono2 = data.Usuario.Telefono2 ?? "";

            if (idUsuario.ToString() != null)
            {
                var usuario = await this._usuarioService.ObtenerPorLogin(usuarioActual);
                usuario.Nombre = nombre;
                usuario.Email = email;
                usuario.Telefono1 = telefono1;
                usuario.Telefono2 = telefono2;

                await this._usuarioService.Actualizar(usuario);
                TempData["APP_RESPONSE"] = "S";
                TempData["APP_MESSAGE"] = "Se actualizaron los datos del usuario " + nombre;
            }
            else
            {
                TempData["APP_RESPONSE"] = "E";
                TempData["APP_MESSAGE"] = "No se pudieron actualizar los datos debido a que el usuario no existe";
            }
            return RedirectToAction("MisDatos");
        }

        //DM-27.04.2025
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarContrasena(UsuarioView data)
        {
            string usuarioActual = HttpContext.User.Identity.Name;
            var idUsuario = data.UsuarioCambiarContrasena.IdUsuario;
            var password = data.UsuarioCambiarContrasena.Password;
            var repetirPassword = data.UsuarioCambiarContrasena.RepetirPassword;

            string claveEncriptada = AppCrypto.Encriptar(password);

            if (password == repetirPassword)
            {
                await this._usuarioService.ActualizarClave(idUsuario, claveEncriptada);
                TempData["APP_RESPONSE"] = "S";
                TempData["APP_MESSAGE"] = "Se cambió la contraseña exitosamente";
            }
            else
            {
                TempData["APP_RESPONSE"] = "E";
                TempData["APP_MESSAGE"] = "No se pudo realizar el cambio de contraseña debido a que las contraseñas no son idénticas";
            }

            return RedirectToAction("MisDatos");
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
