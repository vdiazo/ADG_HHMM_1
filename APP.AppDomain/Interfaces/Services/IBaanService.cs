using APP.AppDomain.DTOs;

namespace APP.AppDomain.Interfaces.Services
{
    public interface IBaaNService
    {
        ClienteDTO ObtenerCliente(string codigoBaan);
        List<ClienteDTO> ListarClientes(string tipoPersona, string numeroDocumento, string zonaVenta, string compania);
    }
}
