namespace APP.AppDomain.DTOs
{
    public class ExpedienteArchivoTableDTO
    {
        public int IdExpedienteArchivo { get; set; }
        public int IdExpediente { get; set; }
        public int IdArchivo { get; set; }
        public string Tipo { get; set; }
        public string TipoDescripcion { get; set; }
        public string Descripcion { get; set; }
        public string NombreArchivoOriginal { get; set; }
        public string Origen { get; set; }
        public string GuidRegistro { get; set; }
        public string? UsuarioCreacion { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public string GuidArchivo { get; set; }

        public string NombreUsuarioCreacion { get; set; }
        public string OrigenUsuario { get; set; }
        public string NombreOrigenArchivo { get; set; }

    }
}
