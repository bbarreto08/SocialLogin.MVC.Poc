using System.Text.Json.Serialization;

namespace SocialLogin.MVC.Poc.Models
{
    public class GoogleIdentityModel
    {
        [JsonPropertyName("credential")]
        public string Credential { get; set; }

        [JsonPropertyName("g_csrf_token")]
        public string G_csrf_token { get; set; }
    }
}
