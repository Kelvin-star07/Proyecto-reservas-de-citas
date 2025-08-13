using System;
using System.Collections.Generic;

namespace Capa_Datos_Reservas;

public partial class Log
{


    
    public int Id { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public DateOnly Fecha { get; set; }

    public TimeOnly Hora { get; set; }

    public string? Accion { get; set; }

    public string? Nivel { get; set; }

}
