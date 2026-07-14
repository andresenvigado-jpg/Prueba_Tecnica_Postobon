using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Prueba.Plataforma.Back.Domain.ViewModels.Seguridad;

namespace Prueba.Plataforma.Back.Service.Security
{
    public class JwtAuthenticationService : IJwtAuthenticationService
    {
        private readonly string _key;
        private readonly double _expiredHours;

        public JwtAuthenticationService(string key, string expiredHours)
        {
            _key = key;
            _expiredHours = Convert.ToDouble(expiredHours.Replace(".", ","));
        }

        public (string Token, DateTime Expira) Authenticate(UserTokenViewModel usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenKey = Encoding.ASCII.GetBytes(_key);
            var expira = DateTime.UtcNow.AddHours(_expiredHours);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = GetClaimsIdentity(usuario),
                Expires = expira,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(tokenKey),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return (tokenHandler.WriteToken(token), expira);
        }

        private static ClaimsIdentity GetClaimsIdentity(UserTokenViewModel usuario)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, usuario.UserName),
                new("documento", usuario.Documento),
                new("correo", usuario.Correo)
            };

            return new ClaimsIdentity(claims);
        }
    }
}