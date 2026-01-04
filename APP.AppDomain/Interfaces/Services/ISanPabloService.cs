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

namespace APP.AppDomain.Interfaces.Services
{
    public interface ISanPabloService
    {
        Task<string> Login(string usuario, string password);
        
        Task<List<CodigoDescripcionDTO>> ListaSedes();
        
        Task<CodigoDescripcionDTO> ObtenerIafa(string codigo);

        Task<List<CodigoDescripcionDTO>> ListaEstados();

        Task<FacturaResponseDTO?> ObtenerFactura(
            string codSede,
            string tipoOrigen,
            string tipoCompro,
            string nroSerie,
            string nroCompro
        );

        Task<ResponseDTO> ActualizarComprobante(
            string codSede, string tipoOrigen,
            string nroSerie, string nroComprobante,
            string codMotivo, string descMotivo,
            string codAresDevolucion, string tipoDevolucion, string fechaDevolucion
        );

        Task<ResponseDTO> ExtornarEstadoComprobante(
            string codSede,
            string nroSerie,
            string nroComprobante
        );

    }
}
