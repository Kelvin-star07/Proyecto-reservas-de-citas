using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;

namespace Capa_Repositorio_Reservass.Interfaces
{
    public interface IGeneracionSlotRepositorio
    {

        ConfiguracionReserva obtenerConfiguracion(DateOnly fecha, string turno);
        List<ReservaCita> ObtenerReservasPorFechaYTurno(DateOnly fecha, string turno);

    }
}
