using System;

namespace APP.AppDomain.DTOs
{
	public class MotivoTableDTO
	{
		public int IdMotivo {get; set;} 
		public string? Motivo { get; set;}
        public int IdSubCategoria { get; set; }
        public string? SubCategoria { get; set; }
        public int IdCategoria { get; set; }
        public string? Categoria { get; set; }

    }
}
