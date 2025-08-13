using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Negocio_Reservass.Models;
using Capa_Repositorio_Reservass.Clases;

namespace Capa_Negocio_Reservass
{
    public class LogicageneracionSlots
    {

         private readonly GeneracionSlotRepositorio _repositorio;

        public LogicageneracionSlots(GeneracionSlotRepositorio _repositorio)    
        {
           this._repositorio = _repositorio;
        }


        public List<Slot> GenerarSlots(DateOnly fecha, string turno)
        {
            try
            {
                var config = _repositorio.obtenerConfiguracion(fecha, turno);
                if (config == null)
                    return null;

                var reservas = _repositorio.ObtenerReservasPorFechaYTurno(fecha, turno);

                var slots = new List<Slot>();
                var horaActual = config.HoraInicio;

                while (horaActual < config.HoraFin)
                {
                    var slotFin = horaActual.AddMinutes(config.DuracionCitas);
                    var reservasCount = reservas.Count(r => r.Hora == horaActual);

                    slots.Add(new Slot
                    {
                        HoraInicio = horaActual,
                        HoraFin = slotFin,
                        CupoDisponible = config.CantidadEstaciones - reservasCount,
                        CapacidadMaxima = config.CantidadEstaciones
                    });

                    horaActual = slotFin;
                }

                return slots;
            }catch(Exception ex) 
            {

                throw new Exception("Hubo un error al generalse los slots " + ex.Message);
            
            
            }
        }













    }
}
