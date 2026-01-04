using APP.AppDomain.DTOs;

namespace APP.AppWeb.Models
{
    public class IafaView
    {
        public IafaDTO Iafa { get; set; }
        public IEnumerable<IafaDTO> ListaIafa { get; set; }
    }
}
