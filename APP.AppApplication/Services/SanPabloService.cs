//------------------------------------------------------------------------------
// <info>
//     Autor: ADG.
//     Versión: 16/04/2025 10:00.
//     Objetivo:
//          Llamada a los APIs de integracion de San Pablo
// <info>
//------------------------------------------------------------------------------

using APP.AppDomain.DTOs;
using APP.AppDomain.DTOs.Integracion;
using APP.AppDomain.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Text.Json;

namespace APP.AppApplication.Services
{
    public class SanPabloService: ISanPabloService
    {
        private readonly IConfiguration _configuration;

        public SanPabloService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        #region Methods

        /// <summary>
        /// Autentifica un usuario y obtiene un token de acceso
        /// </summary>
        public async Task<string> Login(string usuario, string password)
        {
            // Validaciones de entrada
            if (string.IsNullOrWhiteSpace(usuario))
                throw new ArgumentNullException(nameof(usuario), "El usuario no puede estar vacío");

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentNullException(nameof(password), "La contraseña no puede estar vacía");

            var loginUrl = _configuration["AppApiIntegracion:UrlLogin"] ??
                throw new InvalidOperationException("La URL de login no está configurada");

            // Configurar HttpClient con using para disposición adecuada
            using var httpClient = new HttpClient();

            try
            {
                // Realizar la petición POST
                var response = await httpClient.PostAsJsonAsync(loginUrl, new
                {
                    usuario,
                    password
                });

                // Esto lanzará HttpRequestException si el status code no es 200-299
                response.EnsureSuccessStatusCode();

                // Leer y deserializar el contenido
                var responseBody = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true
                };

                var loginResponse = JsonSerializer.Deserialize<UsuarioResponseApiDTO>(responseBody, options) ??
                    throw new InvalidOperationException("La respuesta del servidor no es válida");

                // Validar que el token no esté vacío
                if (string.IsNullOrWhiteSpace(loginResponse.access_token))
                    throw new InvalidOperationException("El token de acceso no fue proporcionado");

                return loginResponse.access_token;
            }
            catch (HttpRequestException ex)
            {
                // Loggear el error (deberías implementar un logger)
                throw new HttpRequestException($"Error al autenticar: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Error al procesar la respuesta del servidor", ex);
            }
        }

        /// <summary>
        /// Obtiene la lista de sedes desde el API de integración
        /// </summary>
        public async Task<List<CodigoDescripcionDTO>>ListaSedes()
        {
            string _usuario = _configuration["AppApiIntegracion:Usuario"] ??
                throw new InvalidOperationException("Parametro Usuario no está configurado");

            string _password = _configuration["AppApiIntegracion:Password"] ??
                throw new InvalidOperationException("Parametro Password no está configurado");

            string token = await Login(_usuario, _password);

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentNullException(nameof(token), "El token no puede estar vacío");
            }

            // Configuración del HttpClient con using para disposición adecuada
            using var httpClient = new HttpClient();

            var lista = new List<CodigoDescripcionDTO>();

            // Configurar headers
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));

            // Obtener URL de configuración
            var sedesUrl = _configuration["AppApiIntegracion:UrlListaSedes"] ??
                throw new InvalidOperationException("La URL de sedes no está configurada");

            httpClient.DefaultRequestHeaders.Authorization =
               new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Realizar la petición GET
            var response = await httpClient.GetAsync(sedesUrl);

            // Validar el estado de la respuesta
            response.EnsureSuccessStatusCode();

            // Leer y deserializar el contenido
            //await using var responseStream = await response.Content.ReadAsStreamAsync();
            var responseBody = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                AllowTrailingCommas = true
            };

            var listaSedes = JsonSerializer.Deserialize<List<CodigoDescripcionResponseApiDTO>>(responseBody, options) ??
                            throw new InvalidOperationException("La respuesta del API es nula");

            // Mapear a DTO de respuesta
            return listaSedes.Select(item => new CodigoDescripcionDTO
            {
                Codigo = item.CODIGO,
                Descripcion = item.DESCRIPCION
            }).ToList();

            
        }

        /// <summary>
        /// Obtiene datos de la Iafa desde el API de integración
        /// </summary>
        public async Task<CodigoDescripcionDTO> ObtenerIafa(string codigo)
        {
            string _usuario = _configuration["AppApiIntegracion:Usuario"] ??
                throw new InvalidOperationException("Parametro Usuario no está configurado");

            string _password = _configuration["AppApiIntegracion:Password"] ??
                throw new InvalidOperationException("Parametro Password no está configurado");

            string token = await Login(_usuario, _password);

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentNullException(nameof(token), "El token no puede estar vacío");
            }

            if (string.IsNullOrWhiteSpace(codigo))
            {
                throw new ArgumentNullException(nameof(codigo), "El token no puede estar vacío");
            }


            // Configuración del HttpClient con using para disposición adecuada
            using var httpClient = new HttpClient();

            var retorno = new CodigoDescripcionDTO();

            // Configurar headers
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));

            // Obtener URL de configuración
            var sedesUrl = _configuration["AppApiIntegracion:UrlObtenerIafa"] ??
                throw new InvalidOperationException("La URL de sedes no está configurada");

            sedesUrl = sedesUrl.Replace("{K_CODCOMPANIA}", codigo);

            httpClient.DefaultRequestHeaders.Authorization =
               new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Realizar la petición GET
            var response = await httpClient.GetAsync(sedesUrl);

            // Validar el estado de la respuesta
            response.EnsureSuccessStatusCode();

            // Leer y deserializar el contenido
            //await using var responseStream = await response.Content.ReadAsStreamAsync();
            var responseBody = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                AllowTrailingCommas = true
            };

            var listaIafa = JsonSerializer.Deserialize<List<CodigoDescripcionResponseApiDTO>>(responseBody, options) ??
                            throw new InvalidOperationException("La respuesta del API es nula");

            foreach (var item in listaIafa)
            {
                retorno = new CodigoDescripcionDTO
                {
                    Codigo = item.CODIGO,
                    Descripcion = item.DESCRIPCION
                };
            }

            return retorno;

        }

        /// <summary>
        /// Obtiene lista de estados desde el API de integración
        /// </summary>
        public async Task<List<CodigoDescripcionDTO>> ListaEstados()
        {
            string _usuario = _configuration["AppApiIntegracion:Usuario"] ??
                throw new InvalidOperationException("Parametro Usuario no está configurado");

            string _password = _configuration["AppApiIntegracion:Password"] ??
                throw new InvalidOperationException("Parametro Password no está configurado");

            string token = await Login(_usuario, _password);

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentNullException(nameof(token), "El token no puede estar vacío");
            }

            // Configuración del HttpClient con using para disposición adecuada
            using var httpClient = new HttpClient();

            //var retorno = new List<CodigoDescripcionDTO>();

            // Configurar headers
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));

            // Obtener URL de configuración
            var sedesUrl = _configuration["AppApiIntegracion:UrlListaEstados"] ??
                throw new InvalidOperationException("La URL de estados no está configurada");

            httpClient.DefaultRequestHeaders.Authorization =
               new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Realizar la petición GET
            var response = await httpClient.GetAsync(sedesUrl);

            // Validar el estado de la respuesta
            response.EnsureSuccessStatusCode();

            // Leer y deserializar el contenido
            await using var responseStream = await response.Content.ReadAsStreamAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                AllowTrailingCommas = true
            };

            var lista = await JsonSerializer.DeserializeAsync<List<CodigoDescripcionResponseApiDTO>>(responseStream, options) ??
                            throw new InvalidOperationException("La respuesta del API es nula");

            // Mapear a DTO de respuesta
            return lista.Select(item => new CodigoDescripcionDTO
            {
                Codigo = item.CODIGO,
                Descripcion = item.DESCRIPCION
            }).ToList();


        }

        /// <summary>
        /// Obtiene datos de factura desde el API de integración
        /// </summary>
        public async Task<FacturaResponseDTO?> ObtenerFactura( 
            string codSede, 
            string tipoOrigen,
            string tipoCompro,
            string nroSerie,
            string nroCompro
        )
        {


            try
            {
                FacturaResponseDTO? factura = null;

                string _usuario = _configuration["AppApiIntegracion:Usuario"] ??
                throw new InvalidOperationException("Parametro Usuario no está configurado");

                string _password = _configuration["AppApiIntegracion:Password"] ??
                    throw new InvalidOperationException("Parametro Password no está configurado");

                string token = await Login(_usuario, _password);

                // Validaciones de entrada
                if (string.IsNullOrWhiteSpace(token))
                    throw new ArgumentNullException(nameof(token), "El token no puede estar vacío");

                if (string.IsNullOrWhiteSpace(tipoOrigen))
                    throw new ArgumentNullException(nameof(tipoOrigen), "El tipoOrigen no puede estar vacía");

                if (string.IsNullOrWhiteSpace(tipoCompro))
                    throw new ArgumentNullException(nameof(tipoCompro), "El tipoCompro no puede estar vacía");

                if (string.IsNullOrWhiteSpace(nroSerie))
                    throw new ArgumentNullException(nameof(nroSerie), "El nroSerie no puede estar vacía");

                if (string.IsNullOrWhiteSpace(nroCompro))
                    throw new ArgumentNullException(nameof(nroCompro), "El nroCompro no puede estar vacía");


                // Configurar HttpClient con using para disposición adecuada
                using var httpClient = new HttpClient();

                // Obtener URL de configuración
                var vurl = _configuration["AppApiIntegracion:UrlObtenerFactura"] ??
                    throw new InvalidOperationException("La URL de login no está configurada");

                // Configurar headers
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

                httpClient.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));

                // Realizar la petición POST
                var responseApi = await httpClient.PostAsJsonAsync(vurl, new
                {
                    COD_SEDE = codSede,
                    //TIP_ORIGEN = tipoOrigen, // 2026.01 Se quito el Origen en el nuevo End Point.
                    TIP_COMPRO = tipoCompro,
                    NRO_SERIE = nroSerie,
                    NRO_COMPRO = nroCompro
                });

                // Esto lanzará HttpRequestException si el status code no es 200-299
                responseApi.EnsureSuccessStatusCode();

                // Leer y deserializar el contenido
                var responseBody = await responseApi.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true
                };

                var responseData = JsonSerializer.Deserialize<FacturaResponseApiDTO>(responseBody, options) ??
                    throw new InvalidOperationException("La respuesta del servidor no es válida");

                if (responseData.ERRCODE == "OK")
                {
                    foreach (var item in responseData.FACTURA)
                    {
                        string fechaEmision = item.FECHA_EMISION;
                        DateTime fechaEmisionDt = DateTime.ParseExact(fechaEmision.Substring(0,10), "MM/dd/yyyy", CultureInfo.InvariantCulture);

                        string fechaEstado = item.FECHA_ESTADO;
                        DateTime fechaEstadoDt = DateTime.ParseExact(fechaEstado.Substring(0, 10), "MM/dd/yyyy", CultureInfo.InvariantCulture);


                        factura = new();
                        factura.Serie = item.NRO_SERIE;
                        factura.Numero = item.NRO_COMPRO;
                        factura.TipoComprobante = item.TIPO_COMPRO_FB;
                        factura.TipoOrigen = item.TIPO_ORIGEN;
                        factura.FechaEmision = fechaEmisionDt;
                        factura.Importe = Convert.ToDecimal(item.IMPORTE_TOTAL);
                        factura.Moneda = item.MONEDA;
                        factura.CodigoIAFA = item.COD_IAFA;
                        factura.TipoNG = item.TIPO_COMRPO_NG;
                        factura.CodigoEstado = item.COD_ESTADO_COMPRO;
                        factura.DniPaciente = item.DNI_PACIENTE;
                        factura.NombrePaciente = item.PACIENTE;

                        factura.FechaEstado = fechaEstadoDt;
                        factura.AnioRegistro = item.ANO_REGISTRO;
                        factura.NumeroRegistro = item.NUM_REGISTRO;

                        return factura;
                    }
                }

                return factura;

    
            }
            catch (HttpRequestException ex)
            {
                // Loggear el error (deberías implementar un logger)
                throw new HttpRequestException($"Error al autenticar: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Error al procesar la respuesta del servidor", ex);
            }
        }

        public async Task<ResponseDTO> ActualizarComprobante(
                                                string codSede, 
                                                string tipoOrigen, 
                                                string nroSerie, 
                                                string nroComprobante, 
                                                string codMotivo,  
                                                string descMotivo, 
                                                string codAresDevolucion, 
                                                string tipoDevolucion, 
                                                string fechaDevolucion)
        {
            ResponseDTO response = new();

            try
            {
                string _usuario = _configuration["AppApiIntegracion:Usuario"] ??
                throw new InvalidOperationException("Parametro Usuario no está configurado");

                string _password = _configuration["AppApiIntegracion:Password"] ??
                    throw new InvalidOperationException("Parametro Password no está configurado");

                string token = await Login(_usuario, _password);

                // Validaciones de entrada
                if (string.IsNullOrWhiteSpace(token))
                    throw new ArgumentNullException(nameof(token), "El token no puede estar vacío");

                if (string.IsNullOrWhiteSpace(tipoOrigen))
                    throw new ArgumentNullException(nameof(tipoOrigen), "El tipoOrigen no puede estar vacía");

                if (string.IsNullOrWhiteSpace(nroSerie))
                    throw new ArgumentNullException(nameof(nroSerie), "El nroSerie no puede estar vacía");

                if (string.IsNullOrWhiteSpace(nroComprobante))
                    throw new ArgumentNullException(nameof(nroComprobante), "El nroComprobante no puede estar vacía");

                if (string.IsNullOrWhiteSpace(codMotivo))
                    throw new ArgumentNullException(nameof(codMotivo), "El codMotivo no puede estar vacía");

                if (string.IsNullOrWhiteSpace(descMotivo))
                    throw new ArgumentNullException(nameof(descMotivo), "El descMotivo no puede estar vacía");

                if (string.IsNullOrWhiteSpace(codAresDevolucion))
                    throw new ArgumentNullException(nameof(codAresDevolucion), "El codAresDevolucion no puede estar vacía");

                if (string.IsNullOrWhiteSpace(tipoDevolucion))
                    throw new ArgumentNullException(nameof(tipoDevolucion), "El tipoDevolucion no puede estar vacía");

                if (string.IsNullOrWhiteSpace(fechaDevolucion))
                    throw new ArgumentNullException(nameof(fechaDevolucion), "El fechaDevolucion no puede estar vacía");

                // Configurar HttpClient con using para disposición adecuada
                using var httpClient = new HttpClient();

                // Obtener URL de configuración
                var vurl = _configuration["AppApiIntegracion:UrlActualizarFactura"] ??
                    throw new InvalidOperationException("La URL de login no está configurada");

                // Configurar headers
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

                httpClient.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));

                // Realizar la petición POST
                var responseApi = await httpClient.PostAsJsonAsync(vurl, new
                {
                    COD_SEDE = codSede,
                    TIP_ORIGEN = tipoOrigen,
                    NRO_SERIE = nroSerie,
                    NRO_COMPRO = nroComprobante,
                    COD_MOTIVO = codMotivo,
                    DSC_MOTIVO = descMotivo,
                    AREA_DEVOL = codAresDevolucion,
                    TIPO_DEVOL = tipoDevolucion,
                    FECHA_DEVOL = fechaDevolucion
                });

                // Esto lanzará HttpRequestException si el status code no es 200-299
                responseApi.EnsureSuccessStatusCode();

                // Leer y deserializar el contenido
                var responseBody = await responseApi.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true
                };

                var responseData = JsonSerializer.Deserialize<ActualizarResponseDTO>(responseBody, options) ??
                    throw new InvalidOperationException("La respuesta del servidor no es válida");

                if (responseData.ERRCODE == "OK")
                {
                    response.Status = "S";
                    response.Message = "";
                }
                else
                {
                    response.Status = "W";
                    response.Message = responseData.ERRMSG;
                }

            }
            catch (Exception ex)
            {
                response.Status = "E";
                response.Message = ex.Message;
            }

            return response;

        }


        public async Task<ResponseDTO> ExtornarEstadoComprobante(
                                                string codSede,
                                                string nroSerie,
                                                string nroComprobante
                                                )
        {
            ResponseDTO response = new();

            try
            {
                string _usuario = _configuration["AppApiIntegracion:Usuario"] ??
                throw new InvalidOperationException("Parametro Usuario no está configurado");

                string _password = _configuration["AppApiIntegracion:Password"] ??
                    throw new InvalidOperationException("Parametro Password no está configurado");

                string token = await Login(_usuario, _password);

                // Validaciones de entrada
                if (string.IsNullOrWhiteSpace(token))
                    throw new ArgumentNullException(nameof(token), "El token no puede estar vacío");

                if (string.IsNullOrWhiteSpace(codSede))
                    throw new ArgumentNullException(nameof(codSede), "El codSede no puede estar vacio");

                if (string.IsNullOrWhiteSpace(nroSerie))
                    throw new ArgumentNullException(nameof(nroSerie), "El nroSerie no puede estar vacía");

                if (string.IsNullOrWhiteSpace(nroComprobante))
                    throw new ArgumentNullException(nameof(nroComprobante), "El nroComprobante no puede estar vacía");


                // Configurar HttpClient con using para disposición adecuada
                using var httpClient = new HttpClient();

                // Obtener URL de configuración
                var vurl = _configuration["AppApiIntegracion:UrlExtornarEstadoComprobante"] ??
                    throw new InvalidOperationException("La URL de login no está configurada");

                // Configurar headers
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

                httpClient.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));

                // Realizar la petición POST
                var responseApi = await httpClient.PostAsJsonAsync(vurl, new
                {
                    COD_SEDE = codSede,
                    NRO_SERIE = nroSerie,
                    NRO_COMPRO = nroComprobante
                });

                // Esto lanzará HttpRequestException si el status code no es 200-299
                responseApi.EnsureSuccessStatusCode();

                // Leer y deserializar el contenido
                var responseBody = await responseApi.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true
                };

                var responseData = JsonSerializer.Deserialize<ExtornarEstadoResponseDTO>(responseBody, options) ??
                    throw new InvalidOperationException("La respuesta del servidor no es válida");

                if (responseData.ERRCODE == "OK")
                {
                    response.Status = "S";
                    response.Message = "";
                }
                else
                {
                    response.Status = "W";
                    response.Message = responseData.ERRMSG;
                }

            }
            catch (Exception ex)
            {
                response.Status = "E";
                response.Message = ex.Message;
            }

            return response;

        }

        #endregion

    }
}
