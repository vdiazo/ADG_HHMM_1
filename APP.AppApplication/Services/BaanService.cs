using APP.AppDomain.Interfaces.Repositories;
using APP.AppDomain.Interfaces.Services;
using APP.AppDomain.DTOs;

namespace APP.AppApplication.Services
{
    public class BaaNService : IBaaNService
    {
        private readonly IBaaNRepository _oracleRepository;

        public BaaNService(IBaaNRepository oracleRepository)
        {
            _oracleRepository = oracleRepository;
        }


        public List<ClienteDTO> ListarClientes(string tipoPersona, string numeroDocumento, string zonaVenta, string compania)
        {
            return _oracleRepository.ListarClientes(
                tipoPersona, numeroDocumento, zonaVenta, compania
            );

        }

        public ClienteDTO ObtenerCliente(string codigoBaan)
        {
            return _oracleRepository.ObtenerCliente(
                codigoBaan
            );
        }

    }
}
