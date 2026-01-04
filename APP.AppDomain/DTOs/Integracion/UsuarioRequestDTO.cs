namespace APP.AppDomain.DTOs.Integracion
{
    public class UsuarioResponseApiDTO
    {
        public string access_token { get; set; }
        public UserInfo userInfo { get; set; }
    }

    public class UserInfo
    {
        public string id { get; set; }
        public string usuario { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string correo { get; set; }
        public string rol { get; set; }
        public object accessToken { get; set; }
    }


}
