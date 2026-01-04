using System.ComponentModel.DataAnnotations;

namespace APP.AppWeb.Models
{
    public class LoginView
    {
        public string Username { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        public bool RememberMe { get; set; }
        public string ClientCaptcha { get; set; }
        public string ActivateCaptcha { get; set; }
        public string ResetCode { get; set; }

        //---------
        public string InstanceName { get; set; }
        public string InstanceDescription { get; set; }
        public string LoginBackgroundColor { get; set; }
        public string Year { get; set; }
        public string CompanyName { get; set; }
        public string Version { get; set; }

        public string WebRootPath { get; set; }

    }
}
