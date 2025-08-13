using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;

namespace Capa_Repositorio_Reservass.Interfaces
{
    public interface IReservaCitaRepositorio
    {



        string ReservarCita(ReservaCita reserva);

        ReservaCita GetReservaCita(int idUsario);

        bool CitaActiva(int idUsuario, DateOnly fecha);

        int contarReservasPorSlot(DateOnly fecha, TimeOnly hora, string turno);

        List<Estacione> obtenerTodasLasEstaciones();

        List<int> obtenerEstacionesOcupadas(DateOnly fecha, TimeOnly hora, string turno);

       

    }
}
