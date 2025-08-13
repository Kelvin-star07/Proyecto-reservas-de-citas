using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Negocio_Reservass.Models
{
    public class ReservaCitaModel
    {

       
        public DateOnly Fecha { get; set; }

        public TimeOnly Hora { get; set; }

        public string Turno { get; set; } = null!;

        public string Estado {  get; set; } = "Pendiente";
    }
}
