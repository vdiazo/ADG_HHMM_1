using System;

namespace APP.AppDomain.DTOs
{
	public class ExpedienteUploadDTO
	{
        #region Properties
        /// <summary>
        /// Gets or sets the IdUpload value.
        /// </summary>
        public string? IdUpload {get; set;}

        /// <summary>
        /// Gets or sets the Linea value.
        /// </summary>
        public int? Linea {get; set;}

        /// <summary>
        /// Gets or sets the CodSede value.
        /// </summary>
        public string? CodSede {get; set;}

        /// <summary>
        /// Gets or sets the Origen value.
        /// </summary>
        public string? Origen {get; set;}

        /// <summary>
        /// Gets or sets the TipoComprobante value.
        /// </summary>
        public string? TipoComprobante {get; set;}

        /// <summary>
        /// Gets or sets the Serie value.
        /// </summary>
        public string? Serie {get; set;}

        /// <summary>
        /// Gets or sets the Numero value.
        /// </summary>
        public string? Numero {get; set;}

        public string? FechaDevolucion { get; set; }

        public string? FechaRecepcionCarta { get; set; }

        public string? Canal { get; set; }
        public string? Observaciones { get; set; }

        /// <summary>
        /// Gets or sets the Estado value.
        /// </summary>
        public string? Estado {get; set;}

        /// <summary>
        /// Gets or sets the Observaciones value.
        /// </summary>
        public string? ObservacionesProceso {get; set;}

        /// <summary>
        /// Gets or sets the NombreOriginalArchivo value.
        /// </summary>
        public string? NombreOriginalArchivo {get; set;}

        /// <summary>
        /// Gets or sets the Archivo value.
        /// </summary>
        public string? Archivo {get; set;}


        /// <summary>
        /// Gets or sets the IdExpediente value.
        /// </summary>
        public int? IdExpediente { get; set; }

        /// <summary>
        /// Gets or sets the GuidRegistro value.
        /// </summary>
        public string? GuidRegistro {get; set;}

        /// <summary>
        /// Gets or sets the UsuarioCreacion value.
        /// </summary>
        public string? UsuarioCreacion {get; set;}

        /// <summary>
        /// Gets or sets the FechaCreacion value.
        /// </summary>
        public DateTime? FechaCreacion {get; set;}

        public int? IdSede { get; set; }
        public int? IdIafa { get; set; }
        public DateTime? FechaEmision { get; set; }
        public decimal? Importe { get; set; }
        public string? Moneda { get; set; }
        public string? TipoNg { get; set; }
        public string? EstadoInicialComprobante { get; set; }
        public string? DniPaciente { get; set; }
        public string? NombrePaciente { get; set; }
        public DateTime? FechaColocacion { get; set; }
        public string? IdRegistroAtencion { get; set; }

        public string? MotivoDescripcion { get; set; }
        public string? GuidArchivoCarta { get; set; }
        public string? NombreArchivoOriginal { get; set; }

        public int? Lote { get; set; }
        public string? NumeroComprobante { get; set; }
        public string? NombreSede { get; set; }
        public string? OrigenDescripcion { get; set; }
        public string? EstadoExpediente { get; set; }
        public string? EstadoExpedienteDescripcion { get; set; }

        #endregion
    }
}
