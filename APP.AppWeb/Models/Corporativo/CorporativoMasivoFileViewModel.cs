namespace APP.AppWeb.Models.Corporativo
{
    public class CorporativoMasivoFileViewModel
    {
        public string IdUpload { get; set; }
        //public IFormFile? archivo { get; set; }
        public string tipoArchivo { get; set; }
        public string descripcion { get; set; }
        public int[] idExpediente { get; set; }
        public string origen { get; set; }

    }
}
