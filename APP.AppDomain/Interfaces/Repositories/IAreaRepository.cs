using APP.AppDomain.DTOs;

namespace APP.AppDomain.Interfaces.Repositories
{
	public interface IAreaRepository
	{
        #region Core methods

        Task<AreaDTO> Obtener(int param);
        Task<AreaDTO> ObtenerPorGuid(string guid);
        Task<IEnumerable<AreaDTO>> Listar();
        Task<int> Agregar(AreaDTO param);
        Task Actualizar(AreaDTO param);
        Task Eliminar(int param);
        Task Inactivar(int param, string usuario);

        #endregion

        #region Custom methods

        //Task<IEnumerable<AreaDTO>> ListarConSede();
        //Task<IEnumerable<AreaDTO>> ListarPorSede(int param);

        #endregion

    }
}
