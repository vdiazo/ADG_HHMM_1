using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace APP.AppInfraestruture.Configurations
{
    public class DatabaseConfig
    {
        private readonly string _gespoConnectionString;
        private readonly string _baanConnectionString;
        private readonly string _oraConnectionString;

        public DatabaseConfig(IConfiguration configuration)
        {
            _gespoConnectionString = configuration.GetConnectionString("GespoConnection") ?? "";
            _baanConnectionString = configuration.GetConnectionString("BaaNConnection") ?? "";
            _oraConnectionString = configuration.GetConnectionString("OracleConnection") ?? "";
        }

        public string GespoConnectionString()
        {
            return _gespoConnectionString;
        }

        public string BaaNConnectionString()
        {
            return _baanConnectionString;
        }
        
        public string GetOraConnectionString()
        {
            return _oraConnectionString;
        }

        public IDbConnection CrearConexion()
        {
            return new SqlConnection(_gespoConnectionString);
        }
    }
}
