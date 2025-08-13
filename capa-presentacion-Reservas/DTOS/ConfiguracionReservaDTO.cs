using System.Text.Json.Serialization;

namespace capa_presentacion_Reservas.DTOS
{
    public class ConfiguracionReservaDTO
    {

        public int Id { get; set; }

        public DateOnly Fecha { get; set; }

        public string Turno { get; set; } = null!;

        public string HoraInicio { get; set; } = string.Empty;

      
        public string HoraFin { get; set; } = string.Empty;

        public int DuracionCitas { get; set; }

        public int CantidadEstaciones { get; set; }




    }
}
