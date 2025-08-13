using System.IdentityModel.Tokens.Jwt;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text;
using Capa_Datos_Reservas;
using Capa_Negocio_Reservass;
using capa_presentacion_Reservas.DTOS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;


namespace capa_presentacion_Reservas.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RegistroUsuarioController : ControllerBase
    {
       
        private readonly LogicaRegistroYLoginUsuario loginUsuario;
        private readonly LogicaGeneracionToken token;


        public RegistroUsuarioController(LogicaRegistroYLoginUsuario usuario, LogicaGeneracionToken token) 
        {
             
        
            this.loginUsuario = usuario;
             this.token = token;
        
        }


        [AllowAnonymous]
        [HttpPost("Registro-usuario")]
        public dynamic RegistroUsuario(RegistroUsuarioDTO usuario) 
        {

            var _user = new RegistroUsuario
            {

                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Edad = usuario.Edad,
                Cedula = usuario.Cedula,
                Sexo = usuario.Sexo,
                Correo = usuario.Correo,
                Contraseña = usuario.Contraseña,
                Dia = usuario.Dia,
                Mes = usuario.Mes,
                Año = usuario.Año,
                Rol = false

            };


            

            var  RegistroUsuario =   loginUsuario.RegistroUsuario(_user);


            if (RegistroUsuario == null)
            {
                return BadRequest(new { message = "No se pudo registrar el usuario (puede que ya exista)" });
            }

            string _token = token.GenerarToken(_user);


            return Ok(new
            {
                token = _token,
                usuario = RegistroUsuario
            });


        }




        [AllowAnonymous]
        [HttpPost("Login-usuario")]
        public dynamic LoginUsuario(string nombre,string contraseña)
        {

            try
            {
                var usuario = loginUsuario.LoginUsuario(nombre, contraseña);

                
                if(usuario == null)
                {
                    return new
                    {
                        Success = false,
                        message = "Credenciales incorrectas",
                        result = ""

                    };


                }

                string tokenString = token.GenerarToken(usuario);

                

                var usuarioDTO = new LoginUsuarioDTO
                {

                    Nombre = usuario.Nombre,
                    Apellido = usuario.Apellido,
                    Rol = usuario.Rol



                };


                return Ok(new
                {
                    token = tokenString,
                    usuario = usuarioDTO
                });

              
              
            }
            catch (Exception ex) 
            {
                return BadRequest(ex.Message);  
                
            }

        }




    }
}
