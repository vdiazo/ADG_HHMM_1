using System.Collections.Generic;
using System.Threading.Tasks;
using APP.AppDomain.DTOs;

namespace APP.AppDomain.Interfaces.Repositories
{
	public interface IClienteRepository 
	{
		public Task<ClienteDTO> ObtenerPorClave(int param);
		public Task<ClienteDTO> ObtenerPorGuid(string guid);
		public Task<List<ClienteDTO>> Listar();
		public Task<int> Agregar(ClienteDTO param);
		public Task Actualizar(ClienteDTO param);
		public Task Eliminar(int param);
	}
}
