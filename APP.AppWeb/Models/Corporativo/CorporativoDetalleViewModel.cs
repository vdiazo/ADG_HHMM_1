using APP.AppDomain.DTOs;
using System.ComponentModel.DataAnnotations;

namespace APP.AppWeb.Models.Corporativo
{
    public class CorporativoDetalleViewModel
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
        public string NombrePaciente { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string Observaciones { get; set; }
        public string EstadoExpediente { get; set; }
        public int EsRemitidoCobranza { get; set; }
        public string EstadoInicialComprobante { get; set; }
        public string GuidRegistro { get; set; }
        public DateTime? FechaRegistro { get; set; }
        public DateTime? FechaRecepcionCarta { get; set; } //AA 2025-08-11

        //[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? FechaColocacion { get; set; }

        public int CantidadAnotaciones { get; set; }

        //Enviar a Sede
        public string GuidRegistroModal { get; set; }
        public string TipoComprobanteModal { get; set; }
        public int IdSedeModal { get; set; }
        public string ComentariosModel { get; set; }
        public string TipoAccion { get; set; }
        public DateTime? FechaRecepcionDocumentos { get; set; }

        //Datos de cierre
        public DateTime? FechaCierre { get; set; }
        public string? UsuarioCierre { get; set; }
        public string? ComentariosCierre { get; set; }
        public string? SerieCierre { get; set; }
        public string? NumeroCierre { get; set; }
        public string? SerieNumeroCierre { get; set; }

        #endregion


        public IEnumerable<SedeDTO> ListaSedes { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaOrigenes { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaTipoComprobante { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaRemitirCobranza { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaCanalRecepcion { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaEstadoProceso { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaEstadoComprobante { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaEsGlobal { get; set; }

        public IEnumerable<ExpedienteArchivoTableDTO> ListaExpedienteArchivos { get; set; }
        public IEnumerable<ExpedienteBitacoraDTO> ListaExpedienteBitacora { get; set; }

        public IEnumerable<ExpedienteAnotacionConsultaDTO> ListaAnotaciones { get; set; } //AA

        public IEnumerable<CodigoDescripcionDTO> ListaTipoArchivo { get; set; }

        public ExpedienteExtornoDTO ExpedienteExtorno { get; set; }
        public string EsExpedienteExtorno { get; set; } = "N";
        public ArchivoDTO ArchivoExtorno { get; set; }

        //
        public bool AutorizaExtornoDevolucion { get; set; } = false;
        public bool HayExpedienteSede { get; set; } = false;

    }
}
