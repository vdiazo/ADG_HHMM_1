using APP.AppDomain.DTOs;
using APP.AppDomain.Interfaces.Repositories;
using APP.AppInfraestruture.Configurations;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.AppInfrastructure.Repositories
{
    public class ReporteRepository : IReporteRepository
    {
        private readonly DatabaseConfig _conexion;
        private readonly string _connectionString;

        public ReporteRepository(DatabaseConfig conexion)
        {
            _connectionString = conexion.GetOraConnectionString();
        }


        public async Task<IEnumerable<ReporteExpedienteDTO>> Listar(int idSede)
        {

            string query = @"SELECT 
                    ID_EXPEDIENTE AS IdExpediente,ID_SEDE as IdSede,TIPO_COMPROBANTE AS TipoComprobante, Serie, Numero, Origen, 
                    Sede, Iafa, Moneda, Importe, RemitidoPorCobranza, CanalRecepcion,UsuarioRegistro,FechaRegistro, FechaEmision, 
                    FechaColocacion, FechaDevolucion, FechaRecepcionFisico, EstadoExpediente,RegistroAtencion,
                    FechaEnvio_a_Sede AS FechaEnvioASede,FechaFinAtencion,MotivoDevolucion, Area, FECHAENVIO_A_AREA AS FechaEnvioAArea, 
                    EstadoAtencion, NombreProfesional,FechaCierre, NotaCreditoSerie, NotaCreditoNumero,ComentarioCierre,
                    EsExtorno,JustificacionExtorno, FechaRecepcionCarta,Lote
                     FROM SGD_REPORTE_FACTURAS_VW
                    WHERE (:IdSede = 0 OR ID_SEDE = :IdSede)";

            using (var db = new OracleConnection(_connectionString))
            {
                var parametros = new DynamicParameters();
                parametros.Add(":IdSede", idSede, DbType.Int32, ParameterDirection.Input);
                return await db.QueryAsync<ReporteExpedienteDTO>(query, parametros);
            }


        }

    }
}
