using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;
using Capa_Repositorio_Reservass.Clases;

namespace Capa_Negocio_Reservass
{
    public class LogicaRegistroYLoginUsuario
    {

        private readonly RegistroUsuarioRepositorio registroUsuario;
       



        public LogicaRegistroYLoginUsuario(RegistroUsuarioRepositorio registroUsuario)
        {

            this.registroUsuario = registroUsuario;


        }



        public string RegistroUsuario(RegistroUsuario usuario)
        {
            try
            {
                if (string.IsNullOrEmpty(usuario.Nombre))
                    throw new Exception("El campo nombre es obligatiro");

                if (string.IsNullOrEmpty(usuario.Apellido))
                    throw new Exception("El campo apellido es obligatiro");

                if (string.IsNullOrEmpty(usuario.Sexo))
                    throw new Exception("El campo sexo es obligatorio");

                if (string.IsNullOrEmpty(usuario.Cedula))
                    throw new Exception("El campo cedula es obligatorio");

                if (usuario.Dia < 0 && usuario.Dia > 31)
                    throw new Exception("El valor del dia debe ser positivo y correcto");

                if (usuario.Mes < 0 && usuario.Mes > 12)
                    throw new Exception("El valor del mes debe ser positivo y menor o igual que 12");

                if (usuario.Año < 1930 && usuario.Año > DateTime.Now.Year)
                    throw new Exception("El valor del anio debe ser correcto");

                if (string.IsNullOrEmpty(usuario.Contraseña) || usuario.Contraseña.Length >10)
                    throw new Exception("El campo contraseñá es obligatorio y menor de 10 digitos");

                if (string.IsNullOrEmpty(usuario.Correo) || !usuario.Correo.Contains("@"))
                {
                    LogicaLogger.getInstancia().Error($"Fallo al intentar registrase {usuario.Nombre} no ingreso bien el correo");
                    throw new Exception("El campo correo es obligatorio y debe tener formato valido");
                }


                if (registroUsuario.BuscarUsuario(usuario.Id))
                {
                    LogicaLogger.getInstancia().Error($"Error al registrase usuario {usuario.Nombre} ya tenia una cuenta");
                    throw new Exception("No se pudo registrar el usuario porque ya existe");
                }

                LogicaLogger.getInstancia().Info($"El usuario {usuario.Nombre} se registro correctamente fecha:{DateTime.Now}");
                return registroUsuario.RegistroUsuario(usuario);

            }
            catch (Exception ex)
            {

                throw new Exception("Hubo un error al registrarse el usuario " + ex.Message);
               


            }


        }

        public RegistroUsuario LoginUsuario(string nombre, string contraseña)
        {
            try
            {


                var usuario = registroUsuario.LoginUsuario(nombre, contraseña);

                if (usuario == null)
                {
                    LogicaLogger.getInstancia().Error($"Fallo al intentar registrase usuario {nombre} ingreso mal sus credenciales");
                    throw new Exception("Usuario o contraseña incorrecta");
                }

          
                if(usuario.Rol && !usuario.Rol)
                {
                    LogicaLogger.getInstancia().Warning("Intento fallido de autenticacion por usuario no registrado");
                    throw new Exception("Error al autenticarte el usuario no es registrado");    
                }



               LogicaLogger.getInstancia().Info($"El usuario {nombre} se autentico correctamente a las {TimeOnly.FromDateTime(DateTime.Now)} el dia {DateOnly.FromDateTime(DateTime.Today)}");
               return usuario;

            }
            catch (Exception ex)
            {
                throw new Exception("Hubo un error al autenticarse el usuario " + ex.Message);
               
            }

        }

    }
}
