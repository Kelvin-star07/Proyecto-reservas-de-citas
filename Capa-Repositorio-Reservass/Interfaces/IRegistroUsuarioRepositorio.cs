using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;

namespace Capa_Repositorio_Reservass.Interfaces
{
    public interface IRegistroUsuarioRepositorio
    {


        string RegistroUsuario(RegistroUsuario usuario);

        RegistroUsuario LoginUsuario(string nombre, string contraseña);


        bool BuscarUsuario(int id);

        int? buscarIdUsuario(string correo);



    }
}
