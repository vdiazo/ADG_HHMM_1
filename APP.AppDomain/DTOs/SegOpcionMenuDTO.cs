using System.ComponentModel.DataAnnotations;

namespace APP.AppDomain.DTOs
{
    public class SegOpcionMenuDTO
    {
        [Key]
        public int CodOpcion { get; set; }
        public string Nombre { get; set; }
        public string Accion { get; set; }
        public int CodOpcionPadre { get; set; }
        public int Orden { get; set; }
    }
}
