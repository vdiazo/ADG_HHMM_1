using APP.AppDomain.DTOs;

namespace APP.AppWeb.Models.Corporativo
{
    public class CorporativoListaViewModel
    {
        public string CodigoSede { get; set; }
        public string Origen { get; set; }
        public string TipoComprobante { get; set; }
        public string Serie { get; set; }
        public string Numero { get; set; }

        public IEnumerable<SedeDTO> ListaSedes { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaEstadoExpediente { get; set; }

        public IEnumerable<CodigoDescripcionDTO> ListaSeries { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaIafas { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaUsuarios { get; set; }
        public string UsuarioActual { get; set; }
        public int IdUsuarioActual { get; set; }

    }



}
