using APP.AppDomain.Settings;
using APP.AppWeb.Models.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using NLog;
using NLog.Web;
using System.Configuration;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var logPath = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
NLog.GlobalDiagnosticsContext.Set("LogDirectory", logPath);

var logger = LogManager.Setup()
                .LoadConfigurationFromAppSettings()
                .GetCurrentClassLogger();


try
{

    var builder = WebApplication.CreateBuilder(args);

    // --- Cultura global es-PE con "a. m." / "p. m." ---
    var defaultCulture = new CultureInfo("es-PE");
    defaultCulture.DateTimeFormat.AMDesignator = "a. m.";
    defaultCulture.DateTimeFormat.PMDesignator = "p. m.";

    builder.Services.Configure<RequestLocalizationOptions>(options =>
    {
        options.DefaultRequestCulture = new RequestCulture(defaultCulture);
        options.SupportedCultures = new List<CultureInfo> { defaultCulture };
        options.SupportedUICultures = new List<CultureInfo> { defaultCulture };
    });

    /*
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index"; // Página de inicio de sesión
        options.AccessDeniedPath = "/Account/AccessDenied"; // Página de acceso denegado
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Tiempo de sesión
    });

    */


    //--
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "ADGSGD2025";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);//Tiempo de Sesion
        options.LoginPath = "/Login/Index";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.SlidingExpiration = true;

        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };



    });

    builder.Services.AddAuthorization();

    ////-- Aplica Autorizacion a todos los controladores. Usar [AllowAnonymous] en la ventana de Login 2025
    //builder.Services.AddControllersWithViews(options =>
    //{
    //    var policy = new AuthorizationPolicyBuilder()
    //        .RequireAuthenticatedUser()
    //        .Build();

    //    options.Filters.Add(new AuthorizeFilter(policy));
    //});


    //--
    builder.Services.AddInjectionExtensions(); //AA

    // Add services to the container.
    builder.Services.AddControllersWithViews();// Para MVC/Razor Pages

    //AA Habilitación de la compilación en tiempo de ejecución para todos los entornos
    //builder.Services.AddRazorPages()
    //    .AddRazorRuntimeCompilation();

    builder.Services.Configure<AppSettingsMail>(builder.Configuration.GetSection("AppSettingsMail"));

    var mvcBuilder = builder.Services.AddRazorPages();

    if (builder.Environment.IsDevelopment())
    {
        mvcBuilder.AddRazorRuntimeCompilation();
    }

    //AA NLog: Setup NLog for Dependency injection
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    //AA
    builder.Services.AddHttpClient();


    // Agregar soporte para sesiones
    builder.Services.AddDistributedMemoryCache();
    builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromMinutes(30); // Tiempo de expiración
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
    });

    builder.Services.AddHttpContextAccessor(); // Necesario para acceder a la sesión

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseSession(); //AA

    
    app.UseRequestLocalization(); //Activa localización ANTES de routing

    app.UseRouting();

    app.UseAuthentication(); // << Aquí se activa el middleware de cookies

    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();


}
catch (Exception ex)
{
    logger.Error(ex, "Stopped program because of exception");
    throw;
}
finally
{
    // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
    NLog.LogManager.Shutdown();
}


