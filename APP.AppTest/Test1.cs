using APP.AppInfraestruture.Configurations;
using APP.AppApplication.Services;
using APP.AppDomain.Interfaces.Repositories;
using APP.AppDomain.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using APP.AppInfrastructure.Repository;

//Microsoft.Extensions.Configuration.IConfiguration
namespace APP.AppTest
{
    [TestClass]
    public sealed class Test1
    {
        private readonly IConfiguration _configuration;
        private IClienteService _miServicio;

        [TestInitialize]
        public void Setup()
        {
            // Configurar el contenedor de inyección de dependencias
            var services = new ServiceCollection();


            // 1️⃣ Crear una configuración en memoria (puedes usar appsettings.json si lo deseas)
            //var configuration = new ConfigurationBuilder()
            //    .AddInMemoryCollection(new Dictionary<string, string>
            //    {
            //    { "ConnectionStrings:MiBaseDeDatos", "Server=miServidor;Database=miBD;User Id=miUsuario;Password=miClave;" }
            //    })
            //    .Build();

            var configuration = new ConfigurationBuilder()
                .Build();

            // Registrar el servicio con su implementación
            services.AddSingleton<IClienteRepository, ClienteRepository>();
            services.AddSingleton<IClienteService, ClienteService>();
            services.AddSingleton<DatabaseConfig>();
            services.AddSingleton<IConfiguration>(configuration);

            //// Registrar el servicio y su dependencia (cadena de conexión)
            //string connectionString = "Server=miServidor;Database=miBD;User Id=miUsuario;Password=miClave;";
            //services.AddSingleton<IMiServicio>(sp => new MiServicio(connectionString));

            // Construir el proveedor de servicios
            var serviceProvider = services.BuildServiceProvider();

            // Resolver el servicio
            _miServicio = serviceProvider.GetRequiredService<IClienteService>();
        }

        [TestMethod]
        public void TestMethod1()
        {

            var lista = _miServicio.Listar();


        }
    }
}
