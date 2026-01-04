namespace APP.AppDomain.DTOs
{
    public class LoginDTO
    {
        public string SituacionRegistro {  get; set; }  
        public DateTime FechaInicioActividad {  get; set; }
        public DateTime FechaFinActividad { get; set; }
        public string TipoAutentificacion { get; set; }
        public DateTime FechaExpiracionClave { get; set; }
        public string Password { get; set; }
    }
}
