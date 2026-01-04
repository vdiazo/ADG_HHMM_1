using APP.AppApplication.Services;
using APP.AppDomain.Interfaces.Repositories;
using APP.AppDomain.Interfaces.Services;
using APP.AppInfraestruture.Configurations;
//using APP.AppInfraestruture.Repositories;

using APP.AppInfrastructure.Repositories;
using APP.AppInfrastructure.Repository;


namespace APP.AppWeb.Models.Extensions
{
    public static class InjectionExtensions
    {
        public static IServiceCollection AddInjectionExtensions(this IServiceCollection services)
        {

            services.AddSingleton<DatabaseConfig>();

            // Add services to the container.

            //---------------------
            //Repositories
            //---------------------
            services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<IBaaNRepository, BaaNRepository>();
            
            services.AddScoped<ISedeRepository, SedeRepository>();
            services.AddScoped<IAreaRepository, AreaRepository>();
            services.AddScoped<IIafaRepository, IafaRepository>();
            services.AddScoped<ICorporacionRepository, CorporacionRepository>();
            services.AddScoped<IExpedienteRepository, ExpedienteRepository>();
            services.AddScoped<ITablaDetalleRepository, TablaDetalleRepository>();
            services.AddScoped<IArchivoRepository, ArchivoRepository>();
            services.AddScoped<IExpedienteArchivoRepository, ExpedienteArchivoRepository>();
            services.AddScoped<IExpedienteMotivoRepository, ExpedienteMotivoRepository>();
            services.AddScoped<IMotivoDevolucionRepository, MotivoDevolucionRepository>();
            services.AddScoped<IExpedienteBitacoraRepository, ExpedienteBitacoraRepository>();
            services.AddScoped<IExpedienteSedeRepository, ExpedienteSedeRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IExpedienteSedeRepository, ExpedienteSedeRepository>();
            services.AddScoped<IExpedienteAreaRepository, ExpedienteAreaRepository>();
            services.AddScoped<IExpedienteProfesionalRepository, ExpedienteProfesionalRepository>();
            services.AddScoped<IExpedienteAnotacionRepository, ExpedienteAnotacionRepository>();
            services.AddScoped<IUsuarioAreaRepository, UsuarioAreaRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<ISedeAreaRepository, SedeAreaRepository>();
            services.AddScoped<ISegMailRepository, SegMailRepository>();
            services.AddScoped<IReporteRepository, ReporteRepository>();
            services.AddScoped<IExpedienteUploadRepository, ExpedienteUploadRepository>();
            services.AddScoped<IExpedienteExtornoRepository, ExpedienteExtornoRepository>();
            services.AddScoped<IParametroRepository, ParametroRepository>();


            //---------------------
            //Services
            //---------------------
            services.AddScoped<IClienteService, ClienteService>();
            services.AddScoped<IBaaNService, BaaNService>();

            services.AddScoped<ISedeService, SedeService>();
            services.AddScoped<IAreaService, AreaService>();
            services.AddScoped<IIafaService, IafaService>();
            services.AddScoped<ICorporacionService, CorporacionService>();
            services.AddScoped<IExpedienteService, ExpedienteService>();
            services.AddScoped<ITablaDetalleService, TablaDetalleService>();
            services.AddScoped<IArchivoService, ArchivoService>();
            services.AddScoped<IExpedienteArchivoService, ExpedienteArchivoService>();
            services.AddScoped<IExpedienteMotivoService, ExpedienteMotivoService>();
            services.AddScoped<IMotivoDevolucionService, MotivoDevolucionService>();
            services.AddScoped<IExpedienteBitacoraService, ExpedienteBitacoraService>();
            services.AddScoped<IExpedienteSedeService, ExpedienteSedeService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IExpedienteSedeService, ExpedienteSedeService>();
            services.AddScoped<IExpedienteAreaService, ExpedienteAreaService>();
            services.AddScoped<IExpedienteProfesionalService, ExpedienteProfesionalService>();
            services.AddScoped<IExpedienteAnotacionService, ExpedienteAnotacionService>();
            services.AddScoped<IUsuarioAreaService, UsuarioAreaService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IMailService, MailService>();
            services.AddScoped<ISedeAreaService, SedeAreaService>();
            services.AddScoped<IReporteService, ReporteService>();
            services.AddScoped<IExpedienteUploadService, ExpedienteUploadService>();
            services.AddScoped<IExpedienteExtornoService, ExpedienteExtornoService>();
            services.AddScoped<IParametroService, ParametroService>();

            services.AddScoped<ISanPabloService, SanPabloService>();
            //services.AddScoped<ISegMailService, SegMailService>();
            


            //---------------------
            return services;

        }

    }
}
