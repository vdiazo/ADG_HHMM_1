using APP.AppDomain.DTOs;

namespace APP.AppWeb.Models
{
    public class SedeView
    {
        public SedeDTO Sede { get; set; }
        public IEnumerable<SedeDTO> ListaSede { get; set; }
    }
}
