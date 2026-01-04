using APP.AppDomain.DTOs;
using APP.AppDomain.Interfaces.Repositories;
using APP.AppDomain.Utils;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace APP.AppInfrastructure.Repositories
{
    public class SegMailRepository : ISegMailRepository
    {
        private readonly ILogger<SegMailRepository> _logger;
        private readonly IParametroRepository _parametroRepository;

        public SegMailRepository(
            ILogger<SegMailRepository> logger,
            IParametroRepository parametroRepository
        )
        {
            _logger = logger;
            _parametroRepository = parametroRepository;
        }

        public async Task EnviarCorreo(EmailDTO param)
        {
           

            try
            {
                var notificarCorreoParam = await _parametroRepository.ObtenerParametro(
                                  AppConstantHelper.PARAMETRO_GRUPO_CORREO_ELECTRONICO,
                                  AppConstantHelper.PARAMETRO_NOTIFICAR_CORREO);

                var correoDemoParam = await _parametroRepository.ObtenerParametro(
                           AppConstantHelper.PARAMETRO_GRUPO_CORREO_ELECTRONICO,
                           AppConstantHelper.PARAMETRO_CORREO_DEMO);


                if (notificarCorreoParam.Valor.ToUpper() == "N")
                {
                    if (string.IsNullOrEmpty(correoDemoParam.Valor))
                    {
                        return;
                    }

                    param.Para = correoDemoParam.Valor;
                
                }

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                var fromEmail = new System.Net.Mail.MailAddress(param.AppMail, param.AppMailName);
                //var toEmail = new System.Net.Mail.MailAddress(param.Para);

                var smtp = new System.Net.Mail.SmtpClient
                {
                    Host = param.AppMailSmtp,
                    Port = Convert.ToInt32(param.AppMailPort),
                    EnableSsl = param.AppsEnableSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromEmail.Address, param.AppMailPassword)
                };


                MailAddress from = fromEmail;
                //MailAddress to = toEmail;

                //MailMessage message = new MailMessage(from, to)
                //{
                //    Subject = param.Asunto,
                //    Body = param.Contenido,
                //    IsBodyHtml = true
                //};

                MailMessage message = new();
                message.From = from;
                message.Subject = param.Asunto;
                message.Body = param.Contenido;
                message.IsBodyHtml = true;

                foreach (var address in param.Para.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    message.To.Add(address);
                }

                if (!string.IsNullOrEmpty(param.ParaCC))
                {
                    //var toEmailCC = new MailAddress(param.ParaCC);
                    // MailAddress bcc = toEmailCC;
                    //message.CC.Add(new MailAddress(param.ParaCC));

                    foreach (var address in param.ParaCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        message.CC.Add(address);
                    }
                }

                //

                if (param.ListaArchivos != null)
                {
                    for (int i = 0; i < param.ListaArchivos.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(param.ListaArchivos[i].RutaArchivo) && !string.IsNullOrEmpty(param.ListaArchivos[i].NombreArchivo))
                        {
                            if (System.IO.File.Exists(param.ListaArchivos[i].RutaArchivo))
                            {
                                Attachment attachArchivo = new Attachment(param.ListaArchivos[i].RutaArchivo, System.Net.Mime.MediaTypeNames.Application.Pdf);

                                attachArchivo.Name = param.ListaArchivos[i].NombreArchivo;

                                message.Attachments.Add(attachArchivo);
                            }
                        }
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(param.RutaArchivo) && !string.IsNullOrEmpty(param.NombreArchivo))
                    {
                        if (System.IO.File.Exists(param.RutaArchivo))
                        {
                            Attachment attachArchivo = new Attachment(param.RutaArchivo, System.Net.Mime.MediaTypeNames.Application.Pdf);

                            attachArchivo.Name = param.NombreArchivo;

                            message.Attachments.Add(attachArchivo);

                        }
                    }
                }

                smtp.Send(message);

            }
            catch (Exception ex)
            {
                string msg = ex.Message;

            }


        }

        public void EnviarCorreoV2(EmailDTO param)
        {
            try
            {
                _logger.LogInformation(param.Para);

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                var fromEmail = new System.Net.Mail.MailAddress(param.AppMail, param.AppMailName);

                var smtp = new System.Net.Mail.SmtpClient
                {
                    Host = param.AppMailSmtp,
                    Port = Convert.ToInt32(param.AppMailPort),
                    EnableSsl = param.AppsEnableSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromEmail.Address, param.AppMailPassword)
                };

                var fromEmail2 = new System.Net.Mail.MailAddress(param.De, param.DeNombre);

                MailAddress from = fromEmail2;

                MailMessage message = new();
                message.From = from;
                message.Subject = param.Asunto;
                message.Body = param.Contenido;
                message.IsBodyHtml = true;

                foreach (var address in param.Para.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    message.To.Add(address);
                }

                if (!string.IsNullOrEmpty(param.ParaCC))
                {
                    foreach (var address in param.ParaCC.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        message.CC.Add(address);
                    }
                }

                //

                if (param.ListaArchivos != null)
                {
                    for (int i = 0; i < param.ListaArchivos.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(param.ListaArchivos[i].RutaArchivo) && !string.IsNullOrEmpty(param.ListaArchivos[i].NombreArchivo))
                        {
                            if (System.IO.File.Exists(param.ListaArchivos[i].RutaArchivo))
                            {
                                Attachment attachArchivo = new Attachment(param.ListaArchivos[i].RutaArchivo, System.Net.Mime.MediaTypeNames.Application.Pdf);

                                attachArchivo.Name = param.ListaArchivos[i].NombreArchivo;

                                message.Attachments.Add(attachArchivo);
                            }
                        }
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(param.RutaArchivo) && !string.IsNullOrEmpty(param.NombreArchivo))
                    {
                        if (System.IO.File.Exists(param.RutaArchivo))
                        {
                            Attachment attachArchivo = new Attachment(param.RutaArchivo, System.Net.Mime.MediaTypeNames.Application.Pdf);

                            attachArchivo.Name = param.NombreArchivo;

                            message.Attachments.Add(attachArchivo);

                        }
                    }
                }

                smtp.Send(message);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }

        }

        public string PreparaCorreo(string titulo1, string titulo2, string parrafo1, string parrafo2, string parrafo3, string rutaMailPlantilla)
        {
            string body;

            using (System.IO.StreamReader reader = new System.IO.StreamReader(rutaMailPlantilla))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("[TITULO1]", titulo1);
            body = body.Replace("[TITULO2]", titulo2);
            body = body.Replace("[PARRAFO1]", parrafo1);
            body = body.Replace("[PARRAFO2]", parrafo2);
            body = body.Replace("[PARRAFO3]", parrafo3);

            return body;
        }

    }
}
