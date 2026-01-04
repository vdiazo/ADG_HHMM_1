using APP.AppDomain.DTOs;
using APP.AppDomain.Interfaces.Repositories;
using APP.AppDomain.Interfaces.Services;
using APP.AppDomain.Settings;
using APP.AppDomain.Utils;
using APP.AppWeb.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace APP.AppWeb.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly ILogger<LoginController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly AppSettingsMail _settingsAppMail;
        private readonly ISegMailRepository _mailRepository;

        private readonly IUsuarioService _usuarioService;
        private readonly ISedeService _sedeService;


        public LoginController(
            ILogger<LoginController> logger,
            IOptions<AppSettingsMail> settingsAppMail,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment,
            ISegMailRepository mailRepository,

            IUsuarioService usuarioService,
            ISedeService sedeService
            )
        {
            _logger = logger;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _webHostEnvironment = webHostEnvironment;
            _settingsAppMail = settingsAppMail?.Value ?? throw new ArgumentNullException(nameof(settingsAppMail));
            _mailRepository = mailRepository;

            _usuarioService = usuarioService;
            _sedeService = sedeService;
        }

        public IActionResult Index(string? returnUrl)
        {
            LoginView model = new LoginView();
            model.InstanceName = _configuration.GetSection("AppSettings")["InstanceName"] ?? "";
            model.LoginBackgroundColor = _configuration.GetSection("AppSettings")["LoginBackgroundColor"] ?? "";
            model.InstanceDescription = "";
            model.Year = _configuration.GetSection("AppSettings")["Year"] ?? "";
            model.CompanyName = _configuration.GetSection("AppSettings")["CompanyName"] ?? "";
            model.Version = _configuration.GetSection("AppSettings")["Version"] ?? "";
            model.WebRootPath = Url.Action("", "");

            if (!string.IsNullOrEmpty(returnUrl))
            {
                ViewBag.LoginMessage = "Tu sesión ha expirado. Por favor, inicia sesión nuevamente.";
            }

            if (model.WebRootPath == "/")
            {
                model.WebRootPath = "";
            }

            if (model.InstanceName.ToUpper() != "PROD")
            {
                if (model.InstanceName.ToUpper() == "TEST")
                {
                    model.LoginBackgroundColor = _configuration.GetSection("AppSettings")["LoginBackgroundColorTEST"] ?? "";
                    model.InstanceDescription = "INSTANCIA DE PRUEBAS";
                }
                else if (model.InstanceName.ToUpper() == "DEV")
                {
                    model.LoginBackgroundColor = _configuration.GetSection("AppSettings")["LoginBackgroundColorDEV"] ?? "";
                    model.InstanceDescription = "INSTANCIA DE DESARROLLO";
                }
                else if (model.InstanceName.ToUpper() == "QA")
                {
                    model.LoginBackgroundColor = _configuration.GetSection("AppSettings")["LoginBackgroundColorQA"] ?? "";
                    model.InstanceDescription = "INSTANCIA QA";
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginView model)
        {
            bool autenticado = false;
            string instancia = _configuration["AppSettings:InstanceName"] ?? "";
            string applicationCode = _configuration["AppSettings:ApplicationCode"] ?? "";

            try
            {
                if (model.Username.Contains("@"))
                {
                    model.Username = model.Username.Split('@')[0];
                }

                var usuario = await _usuarioService.ObtenerPorLogin(model.Username);

                if (usuario == null)
                {
                    SetModelView(model);
                    ViewBag.LoginMessage = "Credenciales ingresadas son invalidas";
                    return View(model);
                }

                if (usuario.Activo != 1)
                {
                    SetModelView(model);
                    ViewBag.LoginMessage = "Credenciales ingresadas son invalidas";
                    return View(model);
                }

                if (DateTime.Now < usuario.FechaInicio || DateTime.Now > usuario.FechaCaducidad)
                {
                    SetModelView(model);
                    ViewBag.LoginMessage = "Credenciales ingresadas son invalidas";
                    return View(model);
                }

                string nombreSede = await _usuarioService.ObtenerNombreSede(usuario.IdUsuario);
                var areaUsuario = await _usuarioService.ObtenerArea(usuario.IdUsuario);

                if (areaUsuario==null)
                {
                    areaUsuario = new()
                    {
                        Nombre = "",
                        IdArea = 0
                    };
                }

                if (instancia == "PROD")
                {
                    //Login
                    var clave = AppCrypto.DesEncriptar(usuario.Password.Trim());

                    if (string.Compare(model.Password.Trim().ToLower(), clave.ToLower()) != 0)
                    {
                        model.LoginBackgroundColor = _configuration["AppSettings:LoginBackgroundColor"] ?? ""; ;
                        model.Year = _configuration["AppSettings:Year"] ?? ""; ;
                        model.CompanyName = _configuration["AppSettings:CompanyName"] ?? ""; ;
                        model.Version = model.Version = _configuration["AppSettings:Version"] ?? ""; ;
                        model.WebRootPath = Url.Action("", "");
                        if (model.WebRootPath == "/") model.WebRootPath = "";

                        ViewBag.LoginMessage = "Credenciales ingresadas son invalidas";
                        return View(model);
                    }

                    autenticado = true;

                }
                else
                {
                    //DEV, QA
                    autenticado = true;
                }

                //-----------------------------------------

                if (autenticado)
                {
                    var claims = new List<Claim>();
                    claims.Add(new Claim("Usuario", model.Username.ToUpper().Trim()));
                    claims.Add(new Claim("NombreUsuario", usuario.Nombre ?? "".ToUpper()));
                    claims.Add(new Claim("IdUsuario", usuario.IdUsuario.ToString()));
                    claims.Add(new Claim("Email", usuario.Email ?? ""));
                    claims.Add(new Claim("IdSede", usuario.IdSede.ToString() ?? "0"));
                    claims.Add(new Claim("NombreSede", nombreSede));
                    claims.Add(new Claim("IdArea", areaUsuario.IdArea.ToString()));
                    claims.Add(new Claim("NombreArea", areaUsuario.Nombre ?? ""));

                    claims.Add(new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()));
                    claims.Add(new Claim(ClaimTypes.Name, model.Username.Trim()));

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        new AuthenticationProperties
                        {
                            IsPersistent = model.RememberMe,
                            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)//Tiempo de Sesion
                        }
                    );


                    return RedirectToAction("Index", "Home");

                }
                else
                {
                    model.LoginBackgroundColor = _configuration["AppSettings:LoginBackgroundColor"] ?? ""; ;
                    model.Year = _configuration["AppSettings:Year"] ?? ""; ;
                    model.CompanyName = _configuration["AppSettings:CompanyName"] ?? ""; ;
                    model.Version = model.Version = _configuration["AppSettings:Version"] ?? ""; ;
                    model.WebRootPath = Url.Action("", "");
                    if (model.WebRootPath == "/") model.WebRootPath = "";

                    ViewBag.LoginMessage = "Credenciales ingresadas son invalidas";
                }


            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                SetModelView(model);
                ViewBag.LoginMessage = ex.Message;
            }

            return View(model);

        }

        [NonAction]
        public void SetModelView(LoginView model)
        {
            model.InstanceName = _configuration["AppSettings:InstanceName"] ?? "";
            model.Year = _configuration["AppSettings:LoginBackgroundColor"] ?? "";
            model.CompanyName = _configuration["AppSettings:CompanyName"] ?? "";
            model.Version = _configuration["AppSettings:Version"] ?? "";
            model.WebRootPath = Url.Action("", "") ?? "";
            if (model.WebRootPath == "/") model.WebRootPath = "";

            if (model.InstanceName == "PROD")
            {
                model.LoginBackgroundColor = _configuration["AppSettings:LoginBackgroundColor"] ?? "";
            }
            else if (model.InstanceName == "DEV")
            {
                model.LoginBackgroundColor = _configuration["AppSettings:LoginBackgroundColorDEV"] ?? "";
            }
            else if (model.InstanceName == "TEST")
            {
                model.LoginBackgroundColor = _configuration["AppSettings:LoginBackgroundColorTEST"] ?? "";
            }
            else if (model.InstanceName == "QA")
            {
                model.LoginBackgroundColor = _configuration["AppSettings:LoginBackgroundColorQA"] ?? "";
            }
            else
            {
                model.LoginBackgroundColor = _configuration["AppSettings:LoginBackgroundColorDEV"] ?? "";
            }

        }


        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }


        [HttpGet]
        public ActionResult ForgotPassword()
        {
            LoginView model = new LoginView();
            string instancia = _configuration["AppSettings:InstanceName"] ?? "";

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(LoginView model)
        {
            try
            {
                var usuario = await _usuarioService.ObtenerPorLogin(model.Username);

                if (usuario != null)
                {

                    if (string.IsNullOrEmpty(usuario.Email))
                    {
                        ViewBag.LoginMessage = "Su usuario no tiene asociado un correo electrónico, por favor contacte con el Administrador del Sistema";
                        return View(model);
                    }

                    string resetCode = Guid.NewGuid().ToString("N").ToUpper();

                    usuario.CodigoReseteo = resetCode;
                    usuario.FechaModificacion = DateTime.Now;

                    await _usuarioService.Actualizar(usuario);

                    string titulo = "Notificación de Recuperación de Contraseña";

                    EmailDTO appEmail = new EmailDTO();
                    appEmail.AppMail = _settingsAppMail.AppMail;
                    appEmail.AppMailName = _settingsAppMail.AppMailName;
                    appEmail.AppMailPassword = _settingsAppMail.AppMailPassword;
                    appEmail.AppMailPort = _settingsAppMail.AppMailPort;
                    appEmail.AppMailSmtp = _settingsAppMail.AppMailSmtp;
                    appEmail.AppsEnableSsl = _settingsAppMail.AppsEnableSsl;
                    appEmail.Para = usuario.Email;
                    appEmail.ParaCC = "";
                    appEmail.Asunto = titulo;

                    string AppMailPlantilla = _settingsAppMail.AppMailPlantilla;

                    string scheme = HttpContext.Request.Scheme;
                    string link = Url.Action("ResetPassword", "Login", null, scheme) + "/" + resetCode;
                    string webRootPath = _webHostEnvironment.WebRootPath;

                    string pathPlantilla = System.IO.Path.Combine(_webHostEnvironment.WebRootPath, AppMailPlantilla);

                    using (System.IO.StreamReader reader = new System.IO.StreamReader(pathPlantilla))
                    {
                        appEmail.Contenido = reader.ReadToEnd();
                    }

                    string detalle = $"<div>Estimado/a \"{usuario.Nombre}\",<br/><br/></div>" +
                    $"<div>Para recuperar su contraseña haga clic sobre el siguiente enlace: </div><br/>" +
                    $"<div style=\"text-align: center; margin: 20px 0;\">" +
                    $"<a href=\"{link}\" style=\"color:blue;\"><strong>Restablecer Contraseña</strong></a>" +
                    $"</div>" +
                    "<br/><div>Si tienes algún inconveniente para ingresar o necesitas asistencia, no dudes en contactarnos.</div>";

                    appEmail.Contenido = appEmail.Contenido.Replace("{{P_TITULO}}", titulo);
                    appEmail.Contenido = appEmail.Contenido.Replace("{{P_DETALLE}}", detalle);
                    appEmail.Contenido = appEmail.Contenido.Replace("{{P_URL}}", _settingsAppMail.AppUrlApplication);

                    try
                    {
                        if (!string.IsNullOrWhiteSpace(appEmail.Para))
                        {
                            System.Threading.Thread email2 = new System.Threading.Thread(delegate ()
                            {
                                _mailRepository.EnviarCorreo(appEmail);
                            });

                            email2.IsBackground = true;
                            email2.Start();
                        }
                    }
                    catch (Exception ex2)
                    {
                        _logger.LogError(ex2.ToString());
                    }

                    ViewBag.LoginMessage = "En breve se le enviará instrucciones a su correo electrónico: " + usuario.Email;

                }
                else
                {
                    ViewBag.LoginMessage = "Usuario no existe";
                }

                return View(model);


            }
            catch (Exception ex)
            {
                SetModelView(model);
                ViewBag.LoginMessage = ex.Message;
                return View(model);
            }

        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string id)
        {

            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction("HttpNotFound");
            }

            var usuario = await _usuarioService.ObtenerPorCodigoReseteo(id);

            if (usuario != null)
            {

                LoginView model = new LoginView
                {
                    ResetCode = id,
                    Username = usuario.Login
                };

                return View(model);

            }
            else
            {
                return RedirectToAction("HttpNotFound");
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(LoginView model)
        {

            try
            {

                if (model.Password != model.ConfirmPassword)
                {

                    ViewBag.LoginMessage = "Contraseñas ingresadas no coinciden";

                    return View(model);

                }

                var usuario = await _usuarioService.ObtenerPorCodigoReseteo(model.ResetCode);
                if (usuario == null)
                {
                    ViewBag.LoginMessage = "Token no válido";
                    return View(model);
                }

                string claveEncriptada = AppCrypto.Encriptar(model.Password);

                await this._usuarioService.ActualizarClave(usuario.IdUsuario, claveEncriptada);

                return RedirectToAction("ResetPasswordSuccessfully");

            }
            catch (Exception ex)
            {
                SetModelView(model);
                ViewBag.LoginMessage = ex.Message;
                return View(model);
            }

        }

        [HttpGet]
        public ActionResult ResetPasswordSuccessfully()
        {
            LoginView model = new LoginView();

            return View(model);
        }

    }
}
