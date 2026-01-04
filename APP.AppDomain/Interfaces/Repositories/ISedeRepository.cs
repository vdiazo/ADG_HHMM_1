using APP.AppDomain.DTOs;

namespace APP.AppDomain.Interfaces.Repositories
{
	public interface ISedeRepository
	{
        Task<SedeDTO> Obtener(int param);
        Task<SedeDTO> ObtenerPorGuid(string guid);
        Task<IEnumerable<SedeDTO>> Listar();
        Task<int> Agregar(SedeDTO param);
        Task Actualizar(SedeDTO param);
        Task Eliminar(int param);
        Task Inactivar(int param, string usuario);

        //
        Task InactivarPorGuid(string guid, string usuario, DateTime fechaModificacion);
        Task<SedeDTO> ObtenerPorCodigo(string codigo);

    }
}
