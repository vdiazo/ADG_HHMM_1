using System;

namespace APP.AppDomain.DTOs
{
    public class ExpedienteDataTableDTO
    {
        public int IdExpediente { get; set; }
        public int? IdSede { get; set; }
        public int? IdIafa { get; set; }
        public string? Origen { get; set; }
        public string? TipoComprobante { get; set; }
        public int? EsPreLiquidacion { get; set; }
        public string? Serie { get; set; }
        public int? Numero { get; set; }
        public int? AnioPreliquidacion { get; set; }
        public int? NumeroPreliquidacion { get; set; }
        public DateTime? FechaEmision { get; set; }
        public decimal? Importe { get; set; }
        public string? Moneda { get; set; }
        public string? TipoNG { get; set; }
        public string? EstadoInicialComprobante { get; set; }
        public string? CanalRecepcion { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string? Observaciones { get; set; }
        public string? EstadoExpediente { get; set; }
        public DateTime? FechaCierre { get; set; }
        public string? FechaCierreTexto { get; set; }
        public string? SerieRefactura { get; set; }
        public string? NumeroRefactura { get; set; }
        public string? GuidRegistro { get; set; }
        public int? Activo { get; set; }


        //Otros Campos
        public string? NombreSede { get; set; }
        public string? RazonSocial { get; set; }
        public string? NumeroComprobante { get; set; }
        public string? OrigenDescripcion { get; set; }
        public string? EstadoExpedienteDescripcion { get; set; }
        public string? MotivoDescripcion { get; set; }
        public string? Areas { get; set; }
        public string? FechaDevolucionTexto { get; set; }
        public string? FechaEnvioSedeTexto { get; set; }
        public int? NroTotalRegistros { get; set; }
        public int? Avanze { get; set; }
        public int? DiasAtencionTotal { get; set; }
        public string? UsuarioCreacion { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public string? FechaCreacionTexto { get; set; }
        public string? UsuarioModificacion { get; set; }
        public DateTime? FechaModificacion { get; set; }

        public string? EstadoAtencionDescripcion { get; set; }
        public int? Lote { get; set; }

    }
}
