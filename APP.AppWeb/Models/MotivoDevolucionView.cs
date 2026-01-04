using APP.AppDomain.DTOs;

namespace APP.AppWeb.Models
{
    public class MotivoDevolucionView
    {
        public MotivoDevolucionDTO MotivoDevolucion { get; set; }
        public IEnumerable<MotivoDevolucionDTO> ListaMotivoDevolucion { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaCondicionMotivo { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaAreaMotivo { get; set; }

    }
}
