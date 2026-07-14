using Prueba.Plataforma.Back.Domain.ViewModels.Seguridad;
using Prueba.Plataforma.Back.Service.Interfaces.Seguridad;
using Prueba.Plataforma.Back.Service.Security;

namespace Prueba.Plataforma.Back.Service.Implementaciones.Seguridad
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IJwtAuthenticationService _jwtAuthenticationService;

        public AuthService(
            IUsuarioService usuarioService,
            IJwtAuthenticationService jwtAuthenticationService)
        {
            _usuarioService = usuarioService;
            _jwtAuthenticationService = jwtAuthenticationService;
        }

        public async Task<TokenResultViewModel?> Login(LoginViewModel filtro)
        {
            var usuario = await _usuarioService.ValidarCredenciales(filtro.Usuario, filtro.Pass);

            if (usuario == null) return null;

            var (token, expira) = _jwtAuthenticationService.Authenticate(new UserTokenViewModel
            {
                UserName = usuario.UsuarioLogin,
                Documento = usuario.Documento,
                Correo = usuario.Correo
            });

            return new TokenResultViewModel
            {
                Token = token,
                Expira = expira
            };
        }
    }
}