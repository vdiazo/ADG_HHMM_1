using System.ComponentModel.DataAnnotations;

namespace APP.AppDomain.DTOs
{
    public class UserDTO
    {
        [Key]
        public int IdUsuario { get; set; }
        //public int CodUsuario { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string? Email { get; set; }
        public string? NombreCompleto { get; set; }
        //public string? CodPuntoVenta { get; set; }
        public string SituacionRegistro { get; set; }
        
        public int IdSede { get; set; }
        public string NombreSede { get; set; }

        //public string? Telefono { get; set; }
        public string? FlagAdministradorSistema { get; set; }
        public string? TipoAutentificacion { get; set; }

        public DateTime? FechaInicioActividad { get; set; }
        public DateTime? FechaFinActividad { get; set; }
        public DateTime? FechaExpiracionClave { get; set; }
    
    }
}
