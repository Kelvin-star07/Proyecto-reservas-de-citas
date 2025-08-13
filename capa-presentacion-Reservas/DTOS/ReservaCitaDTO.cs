namespace capa_presentacion_Reservas.DTOS
{
    public class ReservaCitaDTO
    {

        public DateOnly Fecha { get; set; }

        public string Hora { get; set; }

        public string Turno { get; set; } = null!;

      

    }
}
