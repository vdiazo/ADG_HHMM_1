using APP.AppDomain.DTOs;

namespace APP.AppWeb.Models.Mantenimientos
{
    public class SedeAreaViewModel
    {
        public int IdSedeFiltro { get; set; }

        public int IdSede { get; set; }
        public int IdArea { get; set; }
        public int Activo { get; set; }
        public bool Estado { get; set; }
        public string GuidRegistro { get; set; }
        public string NombreSede { get; set; }
        public string NombreArea { get; set; }

        public SedeAreaDTO SedeArea { get; set; }
        public IEnumerable<SedeAreaDTO> ListaSedeArea { get; set; }
        public IEnumerable<SedeDTO> ListaSede { get; set; }
        public IEnumerable<AreaDTO> ListaArea { get; set; }
        public List<UsuarioDTO> ListaUsuario { get; set; }
        

    }
}
