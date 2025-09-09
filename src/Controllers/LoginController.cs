using Google.Apis.Auth;
using Microsoft.AspNetCore.Mvc;
using SocialLogin.MVC.Poc.Models;

namespace SocialLogin.MVC.Poc.Controllers
{
    public class LoginController : Controller
    {
        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpPost]
        [Route("Callback")]
        public async Task<IActionResult> Callback([FromForm] GoogleIdentityModel data)
        {
            try
            {
                var validationSettings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new List<string> { "131340678957-sceqntirhpa4mptjviuv0p87f363qfs7.apps.googleusercontent.com" }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(data.Credential, validationSettings);

                var userId = payload.Subject;
                var email = payload.Email;
                var nome = payload.Name;
                var fotoUrl = payload.Picture;

                return RedirectToAction("Index", "Home");
            }
            catch (InvalidJwtException ex)
            {
                return Unauthorized("Token do Google inválido.");
            }
        }
    }
}
