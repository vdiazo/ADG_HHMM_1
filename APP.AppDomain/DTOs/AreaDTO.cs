using System;

namespace APP.AppDomain.DTOs
{
	public class AreaDTO
	{

        #region Properties
        /// <summary>
        /// Gets or sets the ID_AREA value.
        /// </summary>
        public int IdArea { get; set; }

        /// <summary>
        /// Gets or sets the NOMBRE value.
        /// </summary>
        public string? Nombre { get; set; }

        /// <summary>
        /// Gets or sets the ES_FACTURACION value.
        /// </summary>
        public int? EsFacturacion { get; set; }

        /// <summary>
        /// Gets or sets the GUID_REGISTRO value.
        /// </summary>
        public string? GuidRegistro { get; set; }

        /// <summary>
        /// Gets or sets the ACTIVO value.
        /// </summary>
        public int? Activo { get; set; }

        /// <summary>
        /// Gets or sets the USUARIO_CREACION value.
        /// </summary>
        public string? UsuarioCreacion { get; set; }

        /// <summary>
        /// Gets or sets the FECHA_CREACION value.
        /// </summary>
        public DateTime? FechaCreacion { get; set; }

        /// <summary>
        /// Gets or sets the USUARIO_MODIFICACION value.
        /// </summary>
        public string? UsuarioModificacion { get; set; }

        /// <summary>
        /// Gets or sets the FECHA_MODIFICACION value.
        /// </summary>
        public DateTime? FechaModificacion { get; set; }


        public decimal? DiasAtencionMaximo { get; set; }
        public int? EsAreaUsuaria { get; set; }

        #endregion

        #region Custom
        public string NombreSede { get; set; }
        public bool FlagActivo { get; set; }
        public bool FlagFacturacion { get; set; }
        public bool FlagAreaUsuaria { get; set; }
        #endregion
    }
}
