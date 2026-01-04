using APP.AppDomain.Interfaces.Repositories;
using APP.AppInfraestruture.Configurations;
using APP.AppDomain.DTOs;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace APP.AppInfrastructure.Repository
{
    public class BaaNRepository : IBaaNRepository
    {
        private readonly DatabaseConfig _conexion;
        private readonly string _connectionString;

        public BaaNRepository(IConfiguration configuration, DatabaseConfig conexion)
        {
            _conexion = conexion;
            _connectionString = _conexion.BaaNConnectionString();
        }

        public ClienteDTO ObtenerCliente(string codigoBaan)
        {

            ClienteDTO dto = null;

            using (OracleConnection conn = new OracleConnection(_connectionString))
            {
                conn.Open();

                using (OracleCommand command = new OracleCommand("BAAN.XX_CLIENTE_UTIL_PKG.PR_BUSCAR_POR_CODIGO_V2", conn))
                {

                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new OracleParameter("p_cuno", codigoBaan));
                    command.Parameters.Add(new OracleParameter("p_cursor", OracleDbType.RefCursor)).Direction = System.Data.ParameterDirection.Output;

                    using (OracleDataReader dr = command.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
                    {
                        if (dr.Read())
                        {

                            dto = new ClienteDTO();

                            dto.IdCliente = Convert.ToInt32( dr["t$cuno"].ToString().Trim());
                            dto.RazonSocial = dr["t$nama"].ToString().Trim();
                            dto.NumeroDocumento = dr["t$rucn$d"].ToString().Trim();

                        }
                    }
                }

                conn.Close();

            }


            return dto;
        }
        

        public List<ClienteDTO> ListarClientes(string tipoPersona, string numeroDocumento, string zonaVenta, string compania)
        {
            List<ClienteDTO> lista = new List<ClienteDTO>();

            using (OracleConnection conn = new OracleConnection(_connectionString))
            {
                conn.Open();

                using (OracleCommand command = new OracleCommand("BAAN.XX_CLIENTE_UTIL_PKG.PR_BUSCAR", conn))
                {

                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new OracleParameter("p_tipo_persona", tipoPersona));
                    command.Parameters.Add(new OracleParameter("p_numero_documento", numeroDocumento));
                    command.Parameters.Add(new OracleParameter("p_zona_venta", zonaVenta));
                    command.Parameters.Add(new OracleParameter("p_compania", compania));
                    command.Parameters.Add(new OracleParameter("p_cursor", OracleDbType.RefCursor)).Direction = System.Data.ParameterDirection.Output;

                    using (OracleDataReader dr = command.ExecuteReader(System.Data.CommandBehavior.CloseConnection))
                    {
                        while (dr.Read())
                        {
                            ClienteDTO dto = new ClienteDTO
                            {

                                RazonSocial = dr["t$nama"].ToString().Trim(),
                                NumeroDocumento = dr["t$rucn$d"].ToString().Trim()

                            };

                          

                            lista.Add(dto);

                        }
                    }
                }

                conn.Close();

            }

            return lista;

        }




    }
}
