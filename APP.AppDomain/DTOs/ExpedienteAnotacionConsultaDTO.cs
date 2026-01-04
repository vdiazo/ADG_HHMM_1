namespace APP.AppDomain.DTOs
{
    public class ExpedienteAnotacionConsultaDTO
    {
        public int IdExpedienteAnotacion { get; set; }
        public int IdExpediente { get; set; }
        public int IdArea { get; set; }
        public int IdMotivo { get; set; }
        public string Condicion { get; set; }
        public string Area { get; set; }
        public string Motivo { get; set; }
        public string DescripcionMotivo { get; set; }
        public string NombreProfesional { get; set; }
        public string? Anotacion { get; set; }
        public int? IdArchivo { get; set; }
        public string? GuidRegistroArchivo { get; set; }
        public string? NombreArchivo { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public string FechaCreacionTexto { get; set; }
    }
}
