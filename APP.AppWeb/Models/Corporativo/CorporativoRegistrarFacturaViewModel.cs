namespace APP.AppWeb.Models.Corporativo
{
    public class CorporativoRegistrarFacturaViewModel
    {
        public string CodigoSede { get; set; }
        public string Origen { get; set; }
        public string TipoComprobante { get; set; }
        public string Serie { get; set; }
        public string Numero { get; set; }
        public Boolean ForzarRegistro { get; set; }

    }
}
