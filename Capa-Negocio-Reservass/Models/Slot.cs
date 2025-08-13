using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Negocio_Reservass.Models
{
    public class Slot
    {
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public int CupoDisponible { get; set; }
        public int CapacidadMaxima { get; set; }

    }







}
