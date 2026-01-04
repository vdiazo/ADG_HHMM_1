using System.ComponentModel.DataAnnotations;

namespace APP.AppWeb.Models.Corporativo
{
    public class ProfesionalFileUploadViewModel
    {
        public int IdExpedienteAnotacion { get; set; }
        public int IdExpedienteProfesional { get; set; }

        public string GuidExpedienteProfesional { get; set; }

        public int IdUsuarioProfesional { get; set; }


        public IFormFile? Archivo { get; set; }
        public bool ArchivoRemovido { get; set; }
        public string Anotacion { get; set; }

    }
}
