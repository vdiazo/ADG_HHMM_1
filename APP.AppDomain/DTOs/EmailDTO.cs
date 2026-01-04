namespace APP.AppDomain.DTOs
{
    public class EmailDTO
    {
        public string AppMail { get; set; }
        public string AppMailName { get; set; }
        public string AppMailPassword { get; set; }
        public string AppMailPort { get; set; }
        public string AppMailSmtp { get; set; }
        public bool AppsEnableSsl { get; set; }

        //----
        public string De { get; set; }
        public string DeNombre { get; set; }
        public string Para { get; set; }
        public string ParaCC { get; set; }
        public string Asunto { get; set; }
        public string Contenido { get; set; }

        //----
        public List<ArchivoEmailDTO> ListaArchivos { get; set; }
        public string RutaArchivo { get; set; }
        public string NombreArchivo { get; set; }
    }


    public class AppEmailDTO
    {
        public string De { get; set; }
        public List<string> ParaTo { get; set; }
        public List<string> ParaCC { get; set; }
        public List<AppEmailArchivoDTO> Archivos { get; set; }
        public string Titulo { get; set; }
        public string Contenido { get; set; }
        public string Asunto { get; set; }
        public string Plantilla { get; set; }
    }

    public class AppEmailArchivoDTO
    {
        public string Nombre { get; set; }
        public string Base64 { get; set; }
    }

}