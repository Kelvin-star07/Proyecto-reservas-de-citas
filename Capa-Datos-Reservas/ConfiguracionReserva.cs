using System;
using System.Collections.Generic;

namespace Capa_Datos_Reservas;

public partial class ConfiguracionReserva
{
    public int Id { get; set; }

    public DateOnly Fecha { get; set; }

    public string Turno { get; set; } = null!;

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public int DuracionCitas { get; set; }

    public int CantidadEstaciones { get; set; }
}
