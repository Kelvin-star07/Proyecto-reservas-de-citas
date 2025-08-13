using System;
using System.Collections.Generic;

namespace Capa_Datos_Reservas;

public partial class Estacione
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<ReservaCita> ReservaCita { get; set; } = new List<ReservaCita>();
}
