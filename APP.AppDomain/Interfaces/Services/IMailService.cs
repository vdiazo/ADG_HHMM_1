using APP.AppDomain.DTOs;

namespace APP.AppDomain.Interfaces.Services
{
    public interface IMailService
    {
        string PreparaCorreo(string titulo1, string titulo2, string parrafo1, string parrafo2, string parrafo3, string rutaMailPlantilla);
        Task EnviarCorreoAsync(EmailDTO param);
        void EnviarCorreoV2(EmailDTO param);
    }
}
