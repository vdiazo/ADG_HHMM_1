# ADG_HM v3 - Sistema de Gestión Documental

## Descripción del Proyecto

Sistema de Gestión Documental para el manejo de expedientes médicos y facturas. Permite el registro, seguimiento y gestión del flujo de documentos a través de diferentes áreas (Sede, Área, Profesional) con integración a sistemas externos.

## Arquitectura

### Patrón Arquitectónico
Clean Architecture / Layered Architecture con separación clara de responsabilidades:

```
APP.AppWeb (Presentación)
    ↓
APP.AppApplication (Servicios de Aplicación)
    ↓
APP.AppDomain (Entidades y DTOs)
    ↓
APP.AppInfraestruture (Repositorios y Acceso a Datos)
```

### Estructura de Proyectos

- **APP.AppWeb**: ASP.NET Core MVC 8.0
  - Controllers (LoginController, HomeController, CorporativoListaController, etc.)
  - Views (Razor Pages)
  - Models (ViewModels)
  - Extensiones (InjectionExtensions.cs para DI)

- **APP.AppApplication**: Lógica de negocio
  - 27 servicios de aplicación
  - Implementación de casos de uso

- **APP.AppDomain**: Núcleo del dominio
  - 115+ archivos de DTOs
  - Entidades de dominio
  - Interfaces de servicios y repositorios
  - Settings (AppSettingsMail)
  - Utils (AppCrypto para encriptación)

- **APP.AppInfraestruture**: Acceso a datos
  - 27 repositorios con Dapper
  - Configuraciones de base de datos
  - OracleDynamicParameters para Oracle

- **APP.AppTest**: Pruebas
  - MSTest framework

## Stack Tecnológico

### Backend
- **.NET 8.0** (LTS)
- **ASP.NET Core MVC**
- **C# 8.0+** con nullable reference types

### Acceso a Datos
- **Dapper 2.1.66** - Micro ORM
- **Oracle.ManagedDataAccess.Core 23.7.0** - Conexión a Oracle
- **Microsoft.Data.SqlClient 6.0.1** - Conexión a SQL Server (GESPO)

### Librerías Adicionales
- **ClosedXML 0.104.1** - Generación de archivos Excel
- **NLog 5.3.15** - Logging estructurado
- **Humanizer** - Formateo de texto

### Frontend
- ASP.NET Core Razor Views
- Cookie-based authentication

## Base de Datos

### Bases de Datos Soportadas
1. **Oracle** - Base de datos principal (OracleConnection)
2. **SQL Server GESPO** - Datos de clientes (GespoConnection)
3. **Oracle BaaM** - Sistema especializado (BaaNConnection)

### Configuración de Conexión
- Connection strings en `appsettings.json`
- Pooling deshabilitado para Oracle: `pooling=false`
- Uso de procedimientos almacenados con REF CURSOR

## Autenticación y Autorización

### Método de Autenticación
- Cookie-based authentication
- Cookie name: `ADGSGD2025`
- Timeout: 30 minutos con sliding expiration
- Login path: `/Login/Index`

### Claims Capturados
- Usuario, NombreUsuario, IdUsuario
- Email, IdSede, NombreSede
- IdArea, NombreArea
- ClaimTypes.NameIdentifier, ClaimTypes.Name

### Seguridad
- HttpOnly cookies para prevenir XSS
- Anti-forgery tokens en POST
- Queries parametrizados (prevención SQL injection)
- Encriptación de passwords con AppCrypto

## Configuración Multi-Ambiente

### Ambientes Soportados
- **PROD** - Producción
- **QA** - Quality Assurance
- **TEST** - Testing
- **DEV** - Desarrollo

### Configuración por Ambiente
```json
{
  "AppSettings": {
    "ApplicationCode": "SHM" | "PGABO",
    "InstanceName": "PROD" | "QA" | "TEST" | "DEV",
    "BackgroundColorPROD": "#dc3545",
    "BackgroundColorQA": "#ffc107",
    "BackgroundColorTEST": "#17a2b8",
    "BackgroundColorDEV": "#28a745"
  }
}
```

## Inyección de Dependencias

### Ubicación
`APP.AppWeb/Models/Extensions/InjectionExtensions.cs`

### Patrón de Registro
```csharp
services.AddSingleton<DatabaseConfig>();
services.AddScoped<IRepository, Repository>(); // 27 repositorios
services.AddScoped<IService, Service>(); // 27 servicios
```

### Servicios Principales
- ClienteService, UsuarioService, SedeService, AreaService
- ExpedienteService, ExpedienteAreaService, ExpedienteProfesionalService
- MailService, IafaService, BaaNService, ReporteService
- SanPabloService (integración API externa)

## Flujo de Trabajo de Expedientes

### Estados del Expediente
1. **Corporativo/Sede** → Registro inicial
2. **Área** → Asignación a área específica
3. **Profesional** → Asignación a profesional para atención
4. **Cerrado** → Finalización del expediente

### Operaciones Principales
- Registro de expediente
- Envío a área
- Envío a profesional
- Devolución con motivo
- Carga de archivos
- Bitácora de cambios
- Generación de reportes

## Convenciones de Código

### Naming Conventions
- **Controladores**: `{Nombre}Controller.cs`
- **Servicios**: `{Nombre}Service.cs`
- **Repositorios**: `{Nombre}Repository.cs`
- **DTOs**: `{Nombre}DTO.cs`
- **ViewModels**: `{Nombre}ViewModel.cs`

### Patrones de Diseño
- **Repository Pattern** para acceso a datos
- **Service Layer** para lógica de negocio
- **DTO Pattern** para transferencia de datos
- **Dependency Injection** para inversión de control

### Async/Await
- Todos los métodos de servicios y repositorios usan `async/await`
- Métodos terminan en `Async` (ej: `GetByIdAsync`)

## Logging

### Configuración NLog
- Archivo: `nlog.config`
- Logs almacenados en: `logs/`
- Rotación diaria de archivos
- Niveles: Trace, Debug, Info, Warn, Error, Fatal

### Uso
```csharp
private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
Logger.Info("Mensaje de información");
Logger.Error(ex, "Error capturado");
```

## Email

### Configuración
```json
{
  "AppSettingsMail": {
    "AppMail": "email@gmail.com",
    "AppMailPassword": "password",
    "AppMailSmtp": "smtp.gmail.com",
    "AppMailPort": "587",
    "AppMailPlantilla": "wwwroot/templates/email.html"
  }
}
```

### Servicio
- `MailService` para envío de correos
- Soporte para plantillas HTML
- Envío de adjuntos

## Integración Externa

### API San Pablo
Integración con sistema externo para:
- Consulta de sedes
- Consulta de IAFA (instituciones)
- Consulta de estados
- Consulta de facturas
- Actualización de estados

### Endpoints Configurados
- `AppApiIntegracion` - Testing
- `AppApiIntegracionProd` - Producción

## Manejo de Archivos

### Ubicación
Configurado en `AppArchivos.RutaArchivo`

### Tipos de Archivo
- Documentos de expediente
- Archivos de sustento
- Carga masiva (Excel)

### Seguridad
- Validación de tipos de archivo
- Almacenamiento con GUID único
- Control de acceso por usuario

## Mejores Prácticas

### Al Desarrollar
1. **Siempre leer código existente** antes de modificar
2. **Usar patrones existentes** del proyecto
3. **Mantener separación de capas** (no mezclar responsabilidades)
4. **Usar async/await** en todos los métodos de I/O
5. **Validar entrada de usuario** en controllers
6. **Loggear operaciones críticas**

### Al Modificar Base de Datos
1. Usar **queries parametrizados** siempre
2. Preferir **stored procedures** cuando sea posible
3. Manejar **transacciones** para operaciones múltiples
4. Cerrar **conexiones** apropiadamente (using statements)

### Seguridad
1. **No exponer credenciales** en código
2. Usar **anti-forgery tokens** en formularios
3. **Validar permisos** en cada acción
4. **Sanitizar input** del usuario
5. **Loggear intentos de acceso no autorizado**

## Problemas Conocidos

### Warnings Actuales
1. **Nullable reference types** (CS8669, CS8618) - No crítico
2. **APIs obsoletas de criptografía** (SYSLIB0021, SYSLIB0022)
   - MD5CryptoServiceProvider → Usar MD5.Create()
   - TripleDESCryptoServiceProvider → Usar TripleDES.Create()
   - RijndaelManaged → Usar Aes.Create()
3. **Métodos async sin await** (CS1998) - Código sincrónico marcado como async
4. **Variables no usadas** (CS0169) - Campos declarados pero no utilizados

### Áreas de Mejora
1. Implementar pruebas unitarias (proyecto existe pero sin tests)
2. Migrar de algoritmos de encriptación obsoletos a modernos
3. Implementar cache distribuido para escalabilidad (actualmente en memoria)
4. Documentar APIs y métodos públicos
5. Agregar validaciones de modelo más robustas

## Comandos Útiles

### Desarrollo
```bash
# Ejecutar aplicación
dotnet run --project APP.AppWeb/APP.AppWeb.csproj

# Compilar solución
dotnet build

# Restaurar paquetes
dotnet restore

# Ejecutar tests
dotnet test
```

### Base de Datos
- Las conexiones se configuran en `appsettings.json`
- Verificar conectividad antes de ejecutar

## URLs de Desarrollo

- **HTTP**: http://localhost:5084
- **HTTPS**: https://localhost:7046 (requiere certificado confiable)

## Contacto y Soporte

Para reportar issues o preguntas sobre el proyecto, contactar al equipo de desarrollo.

---

**Última actualización**: 2026-01-04
**Versión .NET**: 8.0
**Ambiente**: Desarrollo
