using System.ComponentModel.DataAnnotations;

namespace APP.AppWeb.Models.Corporativo
{
    public class CorporativoFileUploadViewModel
    {
        public int IdExpediente { get; set; }

        public string GuidExpediente { get; set; }

        public IFormFile Archivo { get; set; }

        public string TipoArchivo { get; set; }

        public string Descripcion { get; set; }

    }
}
