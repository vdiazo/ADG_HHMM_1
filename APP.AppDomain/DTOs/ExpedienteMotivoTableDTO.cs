using System;

namespace APP.AppDomain.DTOs
{
    public class ExpedienteMotivoTableDTO
    {
        public int IdExpedienteMotivo { get; set; }
        public int? IdExpediente { get; set; }
        public int? IdMotivo { get; set; }
        public string? Observacion { get; set; }
        public int? Activo { get; set; }
        public string? GuidRegistro { get; set; }
        public string? UsuarioCreacion { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public string? Motivo { get; set; }
        public string? Categoria { get; set; }
        public string? SubCategoria { get; set; }
        public string? DescripcionMotivo { get; set; }

    }
}
