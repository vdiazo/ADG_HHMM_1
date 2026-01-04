using APP.AppDomain.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.AppDomain.Interfaces.Repositories
{
    public interface IReporteRepository
    {
        Task<IEnumerable<ReporteExpedienteDTO>> Listar(int idSede);
    }
}
