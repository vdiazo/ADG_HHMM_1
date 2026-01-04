using APP.AppDomain.DTOs;

namespace APP.AppWeb.Models
{
    public class ExpedienteUploadView
    {
        public IEnumerable<ExpedienteUploadDTO> ListaExpedienteUpload { get; set; }
        public int CantidadTotal { get; set; } = 0;
        public int CantidadCargados { get; set; } = 0;
        public int CantidadObservados { get; set; } = 0;
        public int CantidadValidados { get; set; } = 0;
        public int CantidadProcesados { get; set; } = 0;
        public string IdUpload { get; set; } = "";

        public int Lote { get; set; } = 0;
        public DateTime? FechaLote { get; set; }
        public IEnumerable<CodigoDescripcionDTO> ListaTipoArchivo { get; set; }
        public string TipoArchivo { get; set; }

        public ExpedienteUploadDTO ExpedienteUploadUltimoLote { get; set; }

    }
}
