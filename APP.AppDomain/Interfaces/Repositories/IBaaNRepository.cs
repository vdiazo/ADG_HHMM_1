using APP.AppDomain.DTOs;

namespace APP.AppDomain.Interfaces.Repositories
{
    public interface IBaaNRepository
    {
        ClienteDTO ObtenerCliente(string codigoBaan);
        List<ClienteDTO> ListarClientes(string tipoPersona, string numeroDocumento, string zonaVenta, string compania);
    }
}
