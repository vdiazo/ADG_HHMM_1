using APP.AppDomain.DTOs;
using APP.AppDomain.Interfaces.Repositories;
using APP.AppInfraestruture.MockData;

namespace APP.AppInfraestruture.Repositories.Mock
{
    /// <summary>
    /// Repositorio mock de usuario-área que usa datos en memoria.
    /// Reemplaza la conexión a Oracle para versión de prototipos.
    /// </summary>
    public class MockUsuarioAreaRepository : IUsuarioAreaRepository
    {
        public Task ActualizarCoordinador(UsuarioAreaDTO param)
        {
            var usuarioArea = SecurityMockData.UsuarioAreas
                .FirstOrDefault(ua => ua.IdUsuario == param.IdUsuario && ua.IdArea == param.IdArea);

            if (usuarioArea != null)
            {
                usuarioArea.EsCoordinador = param.EsCoordinador;
            }
            return Task.CompletedTask;
        }

        public Task<int> Agregar(UsuarioAreaDTO param)
        {
            param.GuidRegistro = Guid.NewGuid().ToString();
            SecurityMockData.UsuarioAreas.Add(param);
            return Task.FromResult(1); // Mock ID
        }

        public Task AgregarUsuarioPorArea(UsuarioAreaDTO param)
        {
            param.GuidRegistro = Guid.NewGuid().ToString();
            SecurityMockData.UsuarioAreas.Add(param);
            return Task.CompletedTask;
        }

        public Task Actualizar(UsuarioAreaDTO param)
        {
            var usuarioArea = SecurityMockData.UsuarioAreas
                .FirstOrDefault(ua => ua.GuidRegistro == param.GuidRegistro);

            if (usuarioArea != null)
            {
                usuarioArea.IdUsuario = param.IdUsuario;
                usuarioArea.IdArea = param.IdArea;
                usuarioArea.IdSede = param.IdSede;
                usuarioArea.EsCoordinador = param.EsCoordinador;
                usuarioArea.Activo = param.Activo;
            }
            return Task.CompletedTask;
        }

        public Task Eliminar(int param)
        {
            var usuarioArea = SecurityMockData.UsuarioAreas.FirstOrDefault(ua => ua.IdUsuario == param);
            if (usuarioArea != null)
            {
                SecurityMockData.UsuarioAreas.Remove(usuarioArea);
            }
            return Task.CompletedTask;
        }

        public Task EliminarPorGuid(string param)
        {
            var usuarioArea = SecurityMockData.UsuarioAreas.FirstOrDefault(ua => ua.GuidRegistro == param);
            if (usuarioArea != null)
            {
                SecurityMockData.UsuarioAreas.Remove(usuarioArea);
            }
            return Task.CompletedTask;
        }

        public Task Inactivar(int param, string usuario)
        {
            var usuarioArea = SecurityMockData.UsuarioAreas.FirstOrDefault(ua => ua.IdUsuario == param);
            if (usuarioArea != null)
            {
                usuarioArea.Activo = 0;
            }
            return Task.CompletedTask;
        }

        public Task<IEnumerable<UsuarioAreaDTO>> Listar()
        {
            return Task.FromResult<IEnumerable<UsuarioAreaDTO>>(SecurityMockData.UsuarioAreas);
        }

        public Task<IEnumerable<EmailUsuarioDTO>> ListarEmailUsuarioCoordinadorArea(int idSede, int idArea)
        {
            var coordinadores = from ua in SecurityMockData.UsuarioAreas
                                join u in SecurityMockData.Usuarios on ua.IdUsuario equals u.IdUsuario
                                where ua.IdSede == idSede && ua.IdArea == idArea
                                      && ua.EsCoordinador == 1 && ua.Activo == 1
                                select new EmailUsuarioDTO
                                {
                                    Email = u.Email
                                };

            return Task.FromResult(coordinadores.AsEnumerable());
        }

        public Task<IEnumerable<EmailUsuarioDTO>> ListarEmailUsuarioFacturacionSede(int idSede)
        {
            // Buscar usuarios del área de facturación en la sede especificada
            var facturacionEmails = from ua in SecurityMockData.UsuarioAreas
                                    join u in SecurityMockData.Usuarios on ua.IdUsuario equals u.IdUsuario
                                    join a in SecurityMockData.Areas on ua.IdArea equals a.IdArea
                                    where ua.IdSede == idSede && a.Nombre.Contains("Facturación") && ua.Activo == 1
                                    select new EmailUsuarioDTO
                                    {
                                        Email = u.Email
                                    };

            return Task.FromResult(facturacionEmails.AsEnumerable());
        }

        public Task<IEnumerable<UsuarioAreaDTO>> ListarPorSedeArea(int idSede, int idArea)
        {
            var usuarioAreas = SecurityMockData.UsuarioAreas
                .Where(ua => ua.IdSede == idSede && ua.IdArea == idArea);

            return Task.FromResult(usuarioAreas.AsEnumerable());
        }

        public Task<IEnumerable<UsuarioAreaDTO>> ListarPorUsuario(int idUsuario)
        {
            var usuarioAreas = SecurityMockData.UsuarioAreas
                .Where(ua => ua.IdUsuario == idUsuario);

            return Task.FromResult(usuarioAreas.AsEnumerable());
        }

        public Task<IEnumerable<UsuarioAreaDTO>> ListarUsuarioAsignadasPorArea(int param)
        {
            var usuarioAreas = SecurityMockData.UsuarioAreas
                .Where(ua => ua.IdArea == param && ua.Activo == 1);

            return Task.FromResult(usuarioAreas.AsEnumerable());
        }

        public Task<IEnumerable<UsuarioAreaDTO>> ListarUsuarioAsignadasPorSedeArea(int idSede, int idArea)
        {
            var usuarioAreas = SecurityMockData.UsuarioAreas
                .Where(ua => ua.IdSede == idSede && ua.IdArea == idArea && ua.Activo == 1);

            return Task.FromResult(usuarioAreas.AsEnumerable());
        }

        public Task<UsuarioAreaDTO> Obtener(int param)
        {
            var usuarioArea = SecurityMockData.UsuarioAreas.FirstOrDefault(ua => ua.IdUsuario == param);
            return Task.FromResult(usuarioArea)!;
        }

        public Task<UsuarioAreaDTO> ObtenerPorGuid(string guid)
        {
            var usuarioArea = SecurityMockData.UsuarioAreas.FirstOrDefault(ua => ua.GuidRegistro == guid);
            return Task.FromResult(usuarioArea)!;
        }
    }
}
