using APP.AppDomain.DTOs;
using APP.AppDomain.Interfaces.Repositories;
using APP.AppInfraestruture.MockData;

namespace APP.AppInfraestruture.Repositories.Mock
{
    /// <summary>
    /// Repositorio mock de usuarios que usa datos en memoria.
    /// Reemplaza la conexión a Oracle para versión de prototipos.
    /// </summary>
    public class MockUsuarioRepository : IUsuarioRepository
    {
        public Task<int> Agregar(UsuarioDTO param)
        {
            param.IdUsuario = SecurityMockData.Usuarios.Max(u => u.IdUsuario) + 1;
            param.GuidRegistro = Guid.NewGuid().ToString();
            param.FechaCreacion = DateTime.Now;
            SecurityMockData.Usuarios.Add(param);
            return Task.FromResult(param.IdUsuario);
        }

        public Task Actualizar(UsuarioDTO param)
        {
            var usuario = SecurityMockData.Usuarios.FirstOrDefault(u => u.IdUsuario == param.IdUsuario);
            if (usuario != null)
            {
                usuario.Nombre = param.Nombre;
                usuario.Email = param.Email;
                usuario.Telefono1 = param.Telefono1;
                usuario.Telefono2 = param.Telefono2;
                usuario.Documento = param.Documento;
                usuario.Login = param.Login;
                usuario.Password = param.Password;
                usuario.FechaInicio = param.FechaInicio;
                usuario.FechaCaducidad = param.FechaCaducidad;
                usuario.Activo = param.Activo;
                usuario.IdSede = param.IdSede;
                usuario.FechaModificacion = DateTime.Now;
                usuario.UsuarioModificacion = param.UsuarioModificacion;
            }
            return Task.CompletedTask;
        }

        public Task ActualizarClave(int idUsuario, string claveEncriptada)
        {
            var usuario = SecurityMockData.Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario);
            if (usuario != null)
            {
                usuario.Password = claveEncriptada;
                usuario.FechaModificacion = DateTime.Now;
            }
            return Task.CompletedTask;
        }

        public Task Eliminar(int param)
        {
            var usuario = SecurityMockData.Usuarios.FirstOrDefault(u => u.IdUsuario == param);
            if (usuario != null)
            {
                SecurityMockData.Usuarios.Remove(usuario);
            }
            return Task.CompletedTask;
        }

        public Task Inactivar(int param, string usuario)
        {
            var user = SecurityMockData.Usuarios.FirstOrDefault(u => u.IdUsuario == param);
            if (user != null)
            {
                user.Activo = 0;
                user.FechaModificacion = DateTime.Now;
                user.UsuarioModificacion = usuario;
            }
            return Task.CompletedTask;
        }

        public Task<IEnumerable<UsuarioDTO>> Listar()
        {
            return Task.FromResult<IEnumerable<UsuarioDTO>>(SecurityMockData.Usuarios);
        }

        public Task<IEnumerable<UsuarioDTO>> ListarConsultaUsuario(int IdSede)
        {
            var usuarios = SecurityMockData.Usuarios.Where(u => u.IdSede == IdSede);
            return Task.FromResult<IEnumerable<UsuarioDTO>>(usuarios);
        }

        public Task<IEnumerable<SegOpcionMenuDTO>> ListarMenuPorLogin(string login, string codigoSistema)
        {
            // Obtener el usuario por login
            var usuario = SecurityMockData.Usuarios.FirstOrDefault(u => u.Login == login);

            if (usuario == null)
            {
                return Task.FromResult<IEnumerable<SegOpcionMenuDTO>>(new List<SegOpcionMenuDTO>());
            }

            // Obtener las opciones de menú permitidas para este usuario
            if (SecurityMockData.UsuarioMenuOpciones.TryGetValue(usuario.IdUsuario, out var opcionesPermitidas))
            {
                var menuUsuario = SecurityMockData.MenuOpciones
                    .Where(m => opcionesPermitidas.Contains(m.CodOpcion))
                    .ToList();

                return Task.FromResult<IEnumerable<SegOpcionMenuDTO>>(menuUsuario);
            }

            // Si no hay configuración específica, retornar menú vacío
            return Task.FromResult<IEnumerable<SegOpcionMenuDTO>>(new List<SegOpcionMenuDTO>());
        }

        public Task<IEnumerable<CodigoDescripcionDTO>> ListarPerfilAutorizacion(string login, string codigoSistema)
        {
            // Retornar todos los perfiles de autorización en modo prototipo
            return Task.FromResult<IEnumerable<CodigoDescripcionDTO>>(SecurityMockData.PerfilesAutorizacion);
        }

        public Task<IEnumerable<UsuarioDTO>> ListarPorArea(int idArea)
        {
            var usuariosEnArea = from ua in SecurityMockData.UsuarioAreas
                                 join u in SecurityMockData.Usuarios on ua.IdUsuario equals u.IdUsuario
                                 where ua.IdArea == idArea && ua.Activo == 1
                                 select u;

            return Task.FromResult(usuariosEnArea.AsEnumerable());
        }

        public Task<IEnumerable<UsuarioDTO>> ListarPorSede(int param)
        {
            var usuarios = SecurityMockData.Usuarios.Where(u => u.IdSede == param);
            return Task.FromResult<IEnumerable<UsuarioDTO>>(usuarios);
        }

        public Task<IEnumerable<CodigoDescripcionDTO>> ListarUsurioCodigoDescripcion()
        {
            var codigoDescripcion = SecurityMockData.Usuarios
                .Where(u => u.Activo == 1)
                .Select(u => new CodigoDescripcionDTO
                {
                    Codigo = u.Login,
                    Descripcion = u.Nombre
                });

            return Task.FromResult(codigoDescripcion.AsEnumerable());
        }

        public Task<UsuarioDTO> Obtener(int param)
        {
            var usuario = SecurityMockData.Usuarios.FirstOrDefault(u => u.IdUsuario == param);
            return Task.FromResult(usuario)!;
        }

        public Task<AreaDTO> ObtenerArea(int idUsuario)
        {
            var area = SecurityMockData.ObtenerArea(idUsuario);
            return Task.FromResult(area)!;
        }

        public Task<string> ObtenerNombreArea(int idUsuario)
        {
            var area = SecurityMockData.ObtenerArea(idUsuario);
            return Task.FromResult(area?.Nombre ?? string.Empty);
        }

        public Task<string> ObtenerNombreSede(int idUsuario)
        {
            var nombreSede = SecurityMockData.ObtenerNombreSede(idUsuario);
            return Task.FromResult(nombreSede);
        }

        public Task<UsuarioDTO> ObtenerPorCodigoReseteo(string param)
        {
            var usuario = SecurityMockData.Usuarios.FirstOrDefault(u => u.CodigoReseteo == param);
            return Task.FromResult(usuario)!;
        }

        public Task<UsuarioDTO> ObtenerPorGuid(string guid)
        {
            var usuario = SecurityMockData.Usuarios.FirstOrDefault(u => u.GuidRegistro == guid);
            return Task.FromResult(usuario)!;
        }

        public Task<UsuarioDTO> ObtenerPorLogin(string param)
        {
            var usuario = SecurityMockData.Usuarios.FirstOrDefault(u => u.Login == param);
            return Task.FromResult(usuario)!;
        }
    }
}
