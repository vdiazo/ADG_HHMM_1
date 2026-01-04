using APP.AppDomain.DTOs;

namespace APP.AppWeb.Models.Sede
{
    public class SedeListaViewModel
    {
        public IEnumerable<CodigoDescripcionDTO> ListaEstadoExpediente { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaSeries { get; set; }
        public IEnumerable<IafaDTO> ListaIafas { get; set; }
    }
}
