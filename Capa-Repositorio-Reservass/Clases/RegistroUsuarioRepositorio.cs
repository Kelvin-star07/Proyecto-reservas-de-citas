using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;
using Capa_Repositorio_Reservass.Interfaces;

namespace Capa_Repositorio_Reservass.Clases
{
    public class RegistroUsuarioRepositorio : IRegistroUsuarioRepositorio
    {
        private readonly ReservasCitasContext context;


        public RegistroUsuarioRepositorio(ReservasCitasContext context)
        {
        
            this.context = context;

        }


        public string RegistroUsuario(RegistroUsuario usuario)
        {
            context.RegistroUsuarios.Add(usuario);
            context.SaveChanges();

            return "Registrado correctamente";

        }



        public RegistroUsuario LoginUsuario(string nombre, string contraseña)
        {

            var usuario = context.RegistroUsuarios
                        .FirstOrDefault(u => u.Nombre == nombre && u.Contraseña == contraseña);

           
            return usuario;


        }



        public int? buscarIdUsuario(string correo)
        {


            var user = context.RegistroUsuarios.FirstOrDefault(u => u.Correo == correo);

            if (user == null) {

                return null;
            }

            return user.Id;
        }







        public bool BuscarUsuario(int id)
        {

            var usuario = context.RegistroUsuarios.FirstOrDefault(x =>  x.Id == id);

            if (usuario == null) 
            {
            
                return false;
            
            }

            return true;
        }
    }
}
