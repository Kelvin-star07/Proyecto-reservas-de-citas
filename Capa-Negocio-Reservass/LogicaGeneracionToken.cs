using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;
using Capa_Negocio_Reservass.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Capa_Negocio_Reservass
{
    public class LogicaGeneracionToken
    {

        private readonly IConfiguration _configuration;



        public LogicaGeneracionToken(IConfiguration _configuration)
        {

            this._configuration = _configuration;

        }



        //Configuracion de json web token para darle seguimiento al usuario
        public string GenerarToken(RegistroUsuario usuario) 
        {


            var jwt = _configuration.GetSection("Jwt").Get<JwtModel>();

           


            if (jwt == null)
            {
                throw new Exception("token invalido");
            }


            string id = Convert.ToString(usuario.Id);

            var claims = new[]
            {

                    new Claim(JwtRegisteredClaimNames.Sub, jwt.Subject),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
                    new Claim("id", id),
                    new Claim("Nombre", usuario.Nombre),
                    new Claim("Apellido", usuario.Apellido),
                    new Claim("Correo", usuario.Correo),


            };



            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
            var singing = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken(
                jwt.Issuer,
                jwt.Audience,
                claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: singing
                );


            return new JwtSecurityTokenHandler().WriteToken(token);

        }

    }
}
