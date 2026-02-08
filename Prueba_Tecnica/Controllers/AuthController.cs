using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Prueba_Tecnica.Services;
using Prueba_Tecnica.ViewModels;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Prueba_Tecnica.Controllers
{
    public class AuthController : Controller
    {
        private readonly UsuarioService _usuarioService;

        public AuthController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public IActionResult Register()
        { 
            return View(); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel models)
        {
            var user = _usuarioService.Registrar(models.Nombre, models.Email, models.Password);
            if (user == null)
            {
                ViewBag.Error = "El correo ya está en uso";
                return View();
            }
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login() 
        { 
           return View(); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel models)
        {
            var user = _usuarioService.Login(models.Email, models.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "El correo o contraseña incorrecto");
                return View();
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Nombre)
            };
            var identity=new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme ,principal);

            return RedirectToAction("Index", "Mapa");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }    
    }
}
