using APP.AppDomain.DTOs;

namespace APP.AppDomain.Interfaces.Services
{
	public interface ISedeService
	{
        Task<SedeDTO> Obtener(int param);
        Task<SedeDTO> ObtenerPorGuid(string param);
        Task<IEnumerable<SedeDTO>> Listar();
        Task<int> Agregar(SedeDTO param);
        Task Actualizar(SedeDTO param);
        Task Eliminar(int param);
        Task Inactivar(int param, string usuarioModificacion);

        //DM-27.04.2025
        Task InactivarPorGuid(string guid, string usuario, DateTime fechaModificacion);
        Task<SedeDTO> ObtenerPorCodigo(string codigo);

    }
}
