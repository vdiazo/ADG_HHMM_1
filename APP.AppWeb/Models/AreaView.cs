using APP.AppDomain.DTOs;

namespace APP.AppWeb.Models
{
    public class AreaView
    {
        public AreaDTO Area { get; set; }
        public IEnumerable<AreaDTO> ListaArea { get; set; }
    }
}
