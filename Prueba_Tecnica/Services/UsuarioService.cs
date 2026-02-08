using Microsoft.AspNetCore.Identity;
using Prueba_Tecnica.Models;

namespace Prueba_Tecnica.Services
{
    public class UsuarioService
    {
        private static List<Usuario> usuarios = new List<Usuario>();
        private static int nextId = 1;

        public Usuario? Registrar(string nombre, string email, string password)
        {
            if (usuarios.Any(u => u.Email == email))
                return null;

            var hasher = new PasswordHasher<Usuario>();
            var usuario = new Usuario
            {
                Id = nextId++,
                Nombre = nombre,
                Email = email,
            };
            usuario.PasswordHash = hasher.HashPassword(usuario, password);

            usuarios.Add(usuario);
            return usuario;
        }

        public Usuario? Login(string email, string password)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Email == email);
            if (usuario == null) return null;

            var hasher = new PasswordHasher<Usuario>();
            // Verificar hash
            var result = hasher.VerifyHashedPassword(
                usuario, 
                usuario.PasswordHash, 
                password);

            if(result==PasswordVerificationResult.Failed)
            {
                return null;
            }
            return usuario;
        }
    }
}
