using APP.AppDomain.DTOs;
using APP.AppDomain.Interfaces.Services;
using APP.AppWeb.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;

namespace APP.AppWeb.Controllers
{
    [Authorize]
    public class MenuController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IUsuarioService _usuarioService;

        public MenuController(
            IHttpClientFactory httpClientFactory, 
            IHttpContextAccessor httpContextAccessor , 
            IConfiguration configuration,
            IUsuarioService usuarioService
        )
        {
            _configuration = configuration;
            _usuarioService = usuarioService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetMenu()
        {
            if (!IsUserAuthenticated())
            {
                await LogoutAndRedirect();
                return RedirectToLogin();
            }

            try
            {
                var identity = GetUserIdentity();
                if (identity == null)
                {
                    await LogoutAndRedirect();
                    return RedirectToLogin();
                }

                var (usuarioActual, idUsuario) = GetUserClaims(identity);
                if (string.IsNullOrEmpty(idUsuario))
                {
                    await LogoutAndRedirect();
                    return RedirectToLogin();
                }

                var appCode = GetAppCode();
                var menuItems = await GetOrLoadMenuItems(usuarioActual, appCode);

                var model = new MenuViewModel
                {
                    ListaOpciones = menuItems
                };

                return PartialView("_menu", model);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error al cargar el menú");
                await LogoutAndRedirect();
                return RedirectToLogin();
            }
        }

        // Métodos auxiliares privados
        private bool IsUserAuthenticated() =>
            User?.Identity != null && User.Identity.IsAuthenticated;

        private async Task LogoutAndRedirect() =>
            await HttpContext.SignOutAsync();

        private IActionResult RedirectToLogin() =>
            RedirectToAction("Index", "Login");

        private ClaimsIdentity GetUserIdentity() =>
            HttpContext.User.Identity as ClaimsIdentity;

        private (string usuarioActual, string idUsuario) GetUserClaims(ClaimsIdentity identity) =>
            (User.Identity.Name, identity.FindFirst("IdUsuario")?.Value);

        private string GetAppCode() =>
            _configuration["AppSettings:ApplicationCode"] ?? string.Empty;

        private async Task<List<SegOpcionMenuDTO>> GetOrLoadMenuItems(string usuarioActual, string appCode)
        {
            var cachedMenu = HttpContext.Session.GetString("SgdMenukey");
            if (cachedMenu != null)
            {
                var menuCachedItems = JsonConvert.DeserializeObject<List<SegOpcionMenuDTO>>(cachedMenu);

                if (menuCachedItems.Count == 0)
                {
                    var menuItems2 = (await _usuarioService.ListarMenuPorLogin(usuarioActual, appCode)).ToList();
                    HttpContext.Session.SetString("SgdMenukey", JsonConvert.SerializeObject(menuItems2));
                    return menuItems2;
                }
                else
                {
                    return menuCachedItems;
                }
            }

            var menuItems = (await _usuarioService.ListarMenuPorLogin(usuarioActual, appCode)).ToList();
            HttpContext.Session.SetString("SgdMenukey", JsonConvert.SerializeObject(menuItems));
            return menuItems;
        }


    }
}
