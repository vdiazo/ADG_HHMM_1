using APP.AppDomain.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.AppDomain.Interfaces.Repositories
{
    public interface ISegMailRepository
    {
        string PreparaCorreo(string titulo1, string titulo2, string parrafo1, string parrafo2, string parrafo3, string rutaMailPlantilla);
        Task EnviarCorreo(EmailDTO param);
        void EnviarCorreoV2(EmailDTO param);
    }
}
