using APP.AppDomain.DTOs;
using System.ComponentModel.DataAnnotations;

namespace APP.AppWeb.Models.Sede
{
    public class SedeDetalleViewModel
    {
        #region Atributos

        public int IdExpediente { get; set; }
        public int IdSede { get; set; }
        public int IdIafa { get; set; }
        public string Ruc { get; set; }
        public string RazonSocial { get; set; }
        public string Origen { get; set; }
        public string TipoComprobante { get; set; }
        public string TipoComprobanteDescripcion { get; set; }
        public string Serie { get; set; }
        public int Numero { get; set; }
        public string SerieNumero { get; set; }
        public DateTime? FechaEmision { get; set; }
        public decimal Importe { get; set; }
        public string Moneda { get; set; }
        public string MonedaDescripcion { get; set; }
        public string TipoNG { get; set; }
        public string CanalRecepcion { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string Observaciones { get; set; }
        public string EstadoExpediente { get; set; }
        public int EsRemitidoCobranza { get; set; }
        public string EstadoInicialComprobante { get; set; }
        public string GuidRegistro { get; set; }
        public string NombrePaciente { get; set; }
        public DateTime? FechaRegistro { get; set; }
        public DateTime? FechaColocacion { get; set; }

        public int CantidadAnotaciones { get; set; }

        //Datos de cierre
        public DateTime? FechaCierre { get; set; }
        public string? UsuarioCierre { get; set; }
        public string? ComentariosCierre { get; set; }
        public string? SerieCierre { get; set; }
        public string? NumeroCierre { get; set; }
        public string? SerieNumeroCierre { get; set; }

        //--
        public DateTime? FechaRecepcionDocumento { get; set; }
       

        //Enviar a Sede
        public string GuidRegistroModal { get; set; }
        public string TipoComprobanteModal { get; set; }
        public int IdSedeModal { get; set; }
        public string ComentariosModel { get; set; }

        #endregion


        public IEnumerable<SedeDTO> ListaSedes { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaOrigenes { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaTipoComprobante { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaRemitirCobranza { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaCanalRecepcion { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaEstadoProceso { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaEstadoComprobante { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaEsGlobal { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaTipoArchivo { get; set; }

        public IEnumerable<ExpedienteArchivoTableDTO> ListaExpedienteArchivos { get; set; }
        public IEnumerable<ExpedienteBitacoraDTO> ListaExpedienteBitacora { get; set; }
        

        // VDO Temporal
        public IEnumerable<ExpedienteAreaTableDTO> ListaAreas { get; set; }
        public IEnumerable<ExpedienteMotivoTableDTO> ListaMotivos { get; set; }
        public IEnumerable<SedeAreaDTO> ListaSedeAreas { get; set; }
        public IEnumerable<ExpedienteAnotacionConsultaDTO> ListaAnotaciones { get; set; } //AA

        public int IdArea { get; set; }
        public int IdMotivo { get; set; }
        //public int IdExpedienteSede { get; set; }



    }
}
