using APP.AppDomain.DTOs;

namespace APP.AppDomain.Utils
{
    public static class AppConstantHelper
    {
        public static string TABLA_ORIGEN = "ORIGEN";
        public static string TABLA_TIPO_COMPROBANTE = "TIPO_COMPROBANTE";
        public static string TABLA_CANAL_RECEPCION = "CANAL_RECEPCION";
        public static string TABLA_ESTADO_COMPROBANTE = "ESTADO_COMPROBANTE";
        public static string TABLA_ESTADO_EXPEDIENTE = "ESTADO_EXPEDIENTE";
        public static string TABLA_MONEDA = "MONEDA";
        public static string TABLA_ES_GLOBAL = "ES_GLOBAL";
        public static string TABLA_TIPO_ARCHIVO = "TIPO_ARCHIVO";
        public static string TABLA_ORIGEN_ARCHIVO = "ORIGEN_ARCHIVO";

        public static int REGISTRO_ACTIVO = 1;
        public static int REGISTRO_INACTIVO = 0;

        public static string MONEDA_SOLES = "S";
        public static string MONEDA_DOLARES = "U";

        public static string TIPO_COMPROBANTE_FACTURA = "01";
        public static string TIPO_COMPROBANTE_BOLETA = "03";

        public static int FLAG_SI = 1;
        public static int FLAG_NO = 0;

        public static string ESTADO_EXPEDIENTE_REGISTRADO = "REGISTRADO";
        public static string ESTADO_EXPEDIENTE_DERIVADO_SEDE = "DERIVADO_SEDE";
        public static string ESTADO_EXPEDIENTE_DERIVADO_AREA = "DERIVADO_AREA";
        public static string ESTADO_EXPEDIENTE_DEVUELTO = "DEVUELTO";
        public static string ESTADO_EXPEDIENTE_CERRADO = "CERRADO";

        public static string ESTADO_ATENCION_REGISTRADO = "REGISTRADO";
        public static string ESTADO_ATENCION_DERIVADO = "DERIVADO";
        public static string ESTADO_ATENCION_ASIGNADO = "ASIGNADO";
        public static string ESTADO_ATENCION_DEVUELTO = "DEVUELTO";
        public static string ESTADO_ATENCION_ATENDIDO = "ATENDIDO";

        public static string ORIGEN_ARCHIVO_CORPORATIVO = "CO";
        public static string ORIGEN_ARCHIVO_SEDE = "SE";
        public static string ORIGEN_ARCHIVO_AREA = "AR";
        public static string ORIGEN_ARCHIVO_PROFESIONAL = "PR";


        public static string UPLOAD_ARCHIVO_CARGADO = "CARGADO";
        public static string UPLOAD_ARCHIVO_VALIDADO = "VALIDADO";
        public static string UPLOAD_ARCHIVO_PROCESADO = "PROCESADO";
        public static string UPLOAD_ARCHIVO_OBSERVADO = "OBSERVADO";

        public static string PARAMETRO_GRUPO_CORREO_ELECTRONICO = "CORREO_ELECTRONICO";
        public static string PARAMETRO_EMAIL = "Email";
        public static string PARAMETRO_NOMBRE = "Nombre";
        public static string PARAMETRO_PASSWORD = "Password";
        public static string PARAMETRO_PORT = "Port";
        public static string PARAMETRO_SMTP = "Smtp";
        public static string PARAMETRO_ENABLE_SSL = "EnableSsl";
        public static string PARAMETRO_NOTIFICAR_CORREO = "NotificarCorreo";
        public static string PARAMETRO_CORREO_DEMO = "CorreoDemo";
        
        public static string PARAMETRO_GRUPO_SISTEMA_DEVOLUCION = "SISTEMA_DEVOLUCION";
        public static string PARAMETRO_CAMBIO_DE_ESTADO = "CambioDeEstado";
        public static string PARAMETRO_EXTORNAR_DEVOLUCION = "ExtornarDevolucion";

        //
        public static string PERFILAUT_EXTORNAR_DEVOLUCION = "AUT_EXTORNAR_DEVOLUCION";

        public static string ESTADO_COMPROBANTE_ANULADO = "00";
        public static string ESTADO_COMPROBANTE_COLOCADO = "02";
        public static string ESTADO_COMPROBANTE_DEVUELTO = "03";

        //
        public static string TIPO_ARCHIVO_CARTA_DEVOLUCION = "CA";


        public static List<CodigoDescripcionDTO> ListaSiNo()
        {
            List<CodigoDescripcionDTO> lista = new();
            lista.Add(new CodigoDescripcionDTO { Codigo = "1", Descripcion = "Si" });
            lista.Add(new CodigoDescripcionDTO { Codigo = "0", Descripcion = "No" });
            return lista;
        }


    }
}
