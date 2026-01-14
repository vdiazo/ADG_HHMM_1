using APP.AppDomain.DTOs;
using APP.AppDomain.Utils;

namespace APP.AppInfraestruture.MockData
{
    /// <summary>
    /// Datos mock en memoria para reemplazar la conexión a base de datos Oracle de seguridad.
    /// Solo para versión de prototipos.
    /// </summary>
    public static class SecurityMockData
    {
        #region Usuarios Mock

        public static List<UsuarioDTO> Usuarios { get; } = new List<UsuarioDTO>
        {
            new UsuarioDTO
            {
                IdUsuario = 1,
                Login = "honorarios",
                Password = AppCrypto.Encriptar("honorarios123"), // Encriptado con Base64
                Nombre = "Juan Perez",
                Email = "honorarios@sistema.com",
                Telefono1 = "999888777",
                Documento = "12345678",
                FechaInicio = DateTime.Now.AddYears(-1),
                FechaCaducidad = DateTime.Now.AddYears(1),
                Activo = 1,
                IdSede = 1,
                Sede = "San Pablo Surco",
                GuidRegistro = Guid.NewGuid().ToString(),
                UsuarioCreacion = "SYSTEM",
                FechaCreacion = DateTime.Now.AddYears(-1),
                Perfil = "Honorarios",
                Area = "Honorarios",
                EsCoordinador = "1"
            },
            new UsuarioDTO
            {
                IdUsuario = 2,
                Login = "jefatura",
                Password = AppCrypto.Encriptar("jefatura123"),
                Nombre = "Luis Gomez",
                Email = "jefatura@sistema.com",
                Telefono1 = "999777666",
                Documento = "87654321",
                FechaInicio = DateTime.Now.AddMonths(-6),
                FechaCaducidad = DateTime.Now.AddYears(1),
                Activo = 1,
                IdSede = 1,
                Sede = "San Pablo Surco",
                GuidRegistro = Guid.NewGuid().ToString(),
                UsuarioCreacion = "SYSTEM",
                FechaCreacion = DateTime.Now.AddMonths(-6),
                Perfil = "Jefatura",
                Area = "Jefatura",
                EsCoordinador = "1"
            },
            new UsuarioDTO
            {
                IdUsuario = 3,
                Login = "tesoreria",
                Password = AppCrypto.Encriptar("tesoreria123"),
                Nombre = "Maria Rodriguez",
                Email = "tesoreria@sistema.com",
                Telefono1 = "999666555",
                Documento = "11223344",
                FechaInicio = DateTime.Now.AddMonths(-3),
                FechaCaducidad = DateTime.Now.AddYears(1),
                Activo = 1,
                IdSede = 1,
                Sede = "San Pablo Surco",
                GuidRegistro = Guid.NewGuid().ToString(),
                UsuarioCreacion = "SYSTEM",
                FechaCreacion = DateTime.Now.AddMonths(-3),
                Perfil = "Tesorería",
                Area = "Tesorería",
                EsCoordinador = "1"
            }
        };

        #endregion

        #region Sedes Mock

        public static List<SedeDTO> Sedes { get; } = new List<SedeDTO>
        {
            new SedeDTO
            {
                IdSede = 1,
                Nombre = "San Pablo Surco",
                Activo = 1
            },
            new SedeDTO
            {
                IdSede = 2,
                Nombre = "Sede Lima",
                Activo = 1
            },
            new SedeDTO
            {
                IdSede = 3,
                Nombre = "Sede Arequipa",
                Activo = 1
            }
        };

        #endregion

        #region Áreas Mock

        public static List<AreaDTO> Areas { get; } = new List<AreaDTO>
        {
            new AreaDTO
            {
                IdArea = 1,
                Nombre = "Honorarios",
                Activo = 1,
                NombreSede = "San Pablo Surco"
            },
            new AreaDTO
            {
                IdArea = 2,
                Nombre = "Jefatura",
                Activo = 1,
                NombreSede = "San Pablo Surco"
            },
            new AreaDTO
            {
                IdArea = 3,
                Nombre = "Tesorería",
                Activo = 1,
                NombreSede = "San Pablo Surco"
            }
        };

        #endregion

        #region Usuario-Área Assignments Mock

        public static List<UsuarioAreaDTO> UsuarioAreas { get; } = new List<UsuarioAreaDTO>
        {
            new UsuarioAreaDTO
            {
                IdUsuario = 1, // honorarios
                IdArea = 1, // Honorarios
                IdSede = 1,
                EsCoordinador = 1,
                Activo = 1
            },
            new UsuarioAreaDTO
            {
                IdUsuario = 2, // jefatura
                IdArea = 2, // Jefatura
                IdSede = 1,
                EsCoordinador = 1,
                Activo = 1
            },
            new UsuarioAreaDTO
            {
                IdUsuario = 3, // tesoreria
                IdArea = 3, // Tesorería
                IdSede = 1,
                EsCoordinador = 1,
                Activo = 1
            }
        };

        #endregion

        #region Menú Mock

        public static List<SegOpcionMenuDTO> MenuOpciones { get; } = new List<SegOpcionMenuDTO>
        {
            // NIVEL 1: Categorías principales (padres)

            // Categoría HONORARIOS
            new SegOpcionMenuDTO
            {
                CodOpcion = 100,
                Nombre = "HONORARIOS",
                Accion = "#",
                CodOpcionPadre = 0,
                Orden = 1
            },

            // Categoría APROBACION
            new SegOpcionMenuDTO
            {
                CodOpcion = 200,
                Nombre = "APROBACION",
                Accion = "#",
                CodOpcionPadre = 0,
                Orden = 2
            },

            // Categoría LIQUIDACION
            new SegOpcionMenuDTO
            {
                CodOpcion = 300,
                Nombre = "LIQUIDACION",
                Accion = "#",
                CodOpcionPadre = 0,
                Orden = 3
            },

            // NIVEL 2: Opciones específicas (hijos)

            // Opciones bajo HONORARIOS (usuario: honorarios)
            new SegOpcionMenuDTO
            {
                CodOpcion = 101,
                Nombre = "Produccion",
                Accion = "/CorporativoLista/Produccion",
                CodOpcionPadre = 100,
                Orden = 1
            },
            new SegOpcionMenuDTO
            {
                CodOpcion = 102,
                Nombre = "Liquidacion",
                Accion = "/CorporativoLista/Liquidacion",
                CodOpcionPadre = 100,
                Orden = 2
            },
            new SegOpcionMenuDTO
            {
                CodOpcion = 103,
                Nombre = "Orden de Pago",
                Accion = "/CorporativoLista/OrdenPago",
                CodOpcionPadre = 100,
                Orden = 3
            },

            // Opción bajo APROBACION (usuario: jefatura)
            new SegOpcionMenuDTO
            {
                CodOpcion = 201,
                Nombre = "Aprobar Orden de Pago",
                Accion = "/CorporativoLista/AprobacionOrdenPago",
                CodOpcionPadre = 200,
                Orden = 1
            },

            // Opción bajo LIQUIDACION (usuario: tesoreria)
            new SegOpcionMenuDTO
            {
                CodOpcion = 301,
                Nombre = "Liquidacion",
                Accion = "/CorporativoLista/PagarOrdenPago",
                CodOpcionPadre = 300,
                Orden = 1
            }
        };

        #endregion

        #region Usuario-Menú Assignments Mock

        // Mapeo de IdUsuario a lista de CodOpcion permitidas (incluye padres e hijos)
        public static Dictionary<int, List<int>> UsuarioMenuOpciones { get; } = new Dictionary<int, List<int>>
        {
            { 1, new List<int> { 100, 101, 102, 103 } },    // honorarios: HONORARIOS (categoría) + Produccion, Liquidacion, Orden de Pago
            { 2, new List<int> { 200, 201 } },              // jefatura: APROBACION (categoría) + Aprobar Orden de Pago
            { 3, new List<int> { 300, 301 } }               // tesoreria: LIQUIDACION (categoría) + Liquidacion
        };

        #endregion

        #region Perfiles de Autorización Mock

        public static List<CodigoDescripcionDTO> PerfilesAutorizacion { get; } = new List<CodigoDescripcionDTO>
        {
            new CodigoDescripcionDTO
            {
                Codigo = "VER_TODOS",
                Descripcion = "Ver todos los expedientes"
            },
            new CodigoDescripcionDTO
            {
                Codigo = "EDITAR",
                Descripcion = "Editar expedientes"
            },
            new CodigoDescripcionDTO
            {
                Codigo = "ELIMINAR",
                Descripcion = "Eliminar expedientes"
            },
            new CodigoDescripcionDTO
            {
                Codigo = "APROBAR",
                Descripcion = "Aprobar documentos"
            }
        };

        #endregion

        #region Métodos Helper

        /// <summary>
        /// Obtiene el nombre de la sede por ID de usuario
        /// </summary>
        public static string ObtenerNombreSede(int idUsuario)
        {
            var usuario = Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario);
            return usuario?.Sede ?? string.Empty;
        }

        /// <summary>
        /// Obtiene el área del usuario
        /// </summary>
        public static AreaDTO? ObtenerArea(int idUsuario)
        {
            var usuarioArea = UsuarioAreas.FirstOrDefault(ua => ua.IdUsuario == idUsuario);
            if (usuarioArea == null) return null;

            return Areas.FirstOrDefault(a => a.IdArea == usuarioArea.IdArea);
        }

        #endregion
    }
}
