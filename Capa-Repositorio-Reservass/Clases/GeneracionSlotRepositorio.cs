using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos_Reservas;
using Capa_Repositorio_Reservass.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Capa_Repositorio_Reservass.Clases
{
    public class GeneracionSlotRepositorio : IGeneracionSlotRepositorio
    {

        private readonly ReservasCitasContext context;



        public GeneracionSlotRepositorio(ReservasCitasContext context)
        {

            this.context = context;
        }


        public ConfiguracionReserva obtenerConfiguracion(DateOnly fecha, string turno)
        {
            var configuracion = context.ConfiguracionReservas.FirstOrDefault(x => x.Fecha == fecha && x.Turno == turno);
            return configuracion;
           
        }

        public List<ReservaCita> ObtenerReservasPorFechaYTurno(DateOnly fecha, string turno)
        {

            return context.ReservaCitas
                .Where(r => r.Fecha == fecha && r.Turno == turno)
                .ToList();
        }
    }
}

