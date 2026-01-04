using APP.AppDomain.DTOs;
using System.Data;

namespace APP.AppDomain.Interfaces.Repositories
{
	public interface IExpedienteUploadRepository
	{
		Task<ExpedienteUploadDTO> Obtener(string idUpload, int linea);
		Task<IEnumerable<ExpedienteUploadDTO>> Listar();
        Task Agregar(ExpedienteUploadDTO param);
		Task Actualizar(ExpedienteUploadDTO param);
		Task Eliminar(string idUpload, int linea);

        Task Registrar(ExpedienteUploadDTO param);
        Task<IEnumerable<ExpedienteUploadDTO>> ListarPorId(string idUpload);
		Task ActualizarProcesoObservado(ExpedienteUploadDTO entidad);
        Task ActualizarProcesoValidado(ExpedienteUploadDTO entidad);
		Task CrearExpedientes(string idUpload, string usuarioCreacion, int idUsuarioCreacion);
        Task<int> UltimoLote();
        Task<IEnumerable<ExpedienteUploadDTO>> ListarPorLote(int param); 

    }
}
