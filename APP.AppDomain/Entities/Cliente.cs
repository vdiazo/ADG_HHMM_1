using System;

namespace APP.AppDomain.Entities
{
	public class Cliente
	{
		#region Properties
		/// <summary>
		/// Gets or sets the Id_cliente value.
		/// </summary>
		public int IdCliente {get; set;} 

		/// <summary>
		/// Gets or sets the Tipo_documento value.
		/// </summary>
		public int? TipoDocumento {get; set;} 

		/// <summary>
		/// Gets or sets the Ero_documento value.
		/// </summary>
		public string? NumeroDocumento {get; set;} 

		/// <summary>
		/// Gets or sets the Nombres value.
		/// </summary>
		public string? Nombres {get; set;} 

		/// <summary>
		/// Gets or sets the Apellidos value.
		/// </summary>
		public string? Apellidos {get; set;} 

		/// <summary>
		/// Gets or sets the Razon_social value.
		/// </summary>
		public string? RazonSocial {get; set;} 

		/// <summary>
		/// Gets or sets the Fecha value.
		/// </summary>
		public DateTime? Fecha {get; set;} 

		/// <summary>
		/// Gets or sets the Guid_registro value.
		/// </summary>
		public string? GuidRegistro {get; set;} 

		/// <summary>
		/// Gets or sets the Estado_registro value.
		/// </summary>
		public string? EstadoRegistro {get; set;} 

		/// <summary>
		/// Gets or sets the Creador value.
		/// </summary>
		public string? Creador {get; set;} 

		/// <summary>
		/// Gets or sets the Fecha_creacion value.
		/// </summary>
		public DateTime? FechaCreacion {get; set;} 

		/// <summary>
		/// Gets or sets the Modificador value.
		/// </summary>
		public string? Modificador {get; set;} 

		/// <summary>
		/// Gets or sets the Fecha_modificacion value.
		/// </summary>
		public DateTime? FechaModificacion {get; set;} 

		#endregion
	}
}
