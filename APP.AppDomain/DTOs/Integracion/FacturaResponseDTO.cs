namespace APP.AppDomain.DTOs.Integracion
{

    public class FacturaResponseApiDTO
    {
        public string ERRCODE { get; set; }
        public string ERRMSG { get; set; }
        public List<FacturaInfoDTO> FACTURA { get; set; }
    }

    public class FacturaInfoDTO
    {
        public string NRO_SERIE { get; set; }
        public string NRO_COMPRO { get; set; }
        public string TIPO_COMPRO_FB { get; set; }
        public string TIPO_ORIGEN { get; set; }
        public string FECHA_EMISION { get; set; }
        public string IMPORTE_TOTAL { get; set; }
        public string MONEDA { get; set; }
        public string COD_IAFA { get; set; }
        public string TIPO_COMRPO_NG { get; set; }
        public string COD_ESTADO_COMPRO { get; set; }
        public string DNI_PACIENTE { get; set; }
        public string PACIENTE { get; set; }
        public string FECHA_ESTADO { get; set; }
        public string ANO_REGISTRO { get; set; }
        public string NUM_REGISTRO { get; set; }


    }

    public class FacturaResponseDTO
    {
        public string Serie { get; set; }
        public string Numero { get; set; }
        public string TipoComprobante { get; set; }
        public string TipoOrigen { get; set; }
        public DateTime FechaEmision { get; set; }
        public decimal Importe { get; set; }
        public string Moneda { get; set; }
        public string CodigoIAFA { get; set; }
        public string TipoNG { get; set; }
        public string CodigoEstado { get; set; }
        public string DniPaciente { get; set; }
        public string NombrePaciente { get; set; }
        public DateTime FechaEstado { get; set; }
        public string AnioRegistro { get; set; }
        public string NumeroRegistro { get; set; }
    }
}
