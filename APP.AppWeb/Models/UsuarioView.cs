using APP.AppDomain.DTOs;

namespace APP.AppWeb.Models
{
    public class UsuarioView
    {
        public UsuarioDTO Usuario { get; set; }
        public UsuarioCambiarContrasenaDTO UsuarioCambiarContrasena { get; set; }

        public IEnumerable<UsuarioDTO> Usuarios { get; set; }
        public IEnumerable<SedeDTO> ListaSede { get; set; }
        public int IdSede { get; set; }

    }
}
