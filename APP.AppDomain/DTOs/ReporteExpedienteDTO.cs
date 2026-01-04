using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.AppDomain.DTOs
{
    public class ReporteExpedienteDTO
    {
        public int IdExpediente { get; set; }
        public int IdSede { get; set; }
        public string TipoComprobante { get; set; }
        public string Serie { get; set; }
        public string Numero { get; set; }
        public string Origen { get; set; }
        public string Sede { get; set; }
        public string Iafa { get; set; }
        public string Moneda { get; set; }
        public decimal Importe { get; set; }

        public string RemitidoPorCobranza { get; set; }
        public string CanalRecepcion { get; set; }
        public string UsuarioRegistro { get; set; }
        
        public DateTime FechaRegistro { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime FechaColocacion { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public DateTime FechaRecepcionFisico { get; set; }
        public string EstadoExpediente { get; set; }
        public string RegistroAtencion { get; set; }

        public DateTime FechaEnvioASede { get; set; }
        public string MotivoDevolucion { get; set; }
        public string Area { get; set; }
        public DateTime FechaEnvioAArea { get; set; }
        public DateTime FechaFinAtencion { get; set; }
        public string EstadoAtencion { get; set; }
        public string NombreProfesional { get; set; }
        public DateTime FechaCierre { get; set; }
        public string NotaCreditoSerie { get; set; }
        public string NotaCreditoNumero { get; set; }
        public string ComentarioCierre { get; set; }
        public string EsExtorno { get; set; }
        public string JustificacionExtorno { get; set; }
        public DateTime FechaRecepcionCarta { get; set; }
        public int Lote { get; set; }
        

    }
}
