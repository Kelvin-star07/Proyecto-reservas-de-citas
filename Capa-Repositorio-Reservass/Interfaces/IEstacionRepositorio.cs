using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Capa_Repositorio_Reservass.Interfaces
{
    public interface IEstacionRepositorio
    {


        string agregarEstacion(Estacione estacion);


        string ModificarEstacion(Estacione estacion);


        List<Estacione> ObtenerEstaciones();

    }
}
