using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Capa_Datos_Reservas;

public partial class ReservaCita
{
    public int Id { get; set; }

    public int IdUsuario { get; set; }

    public int IdEstacion { get; set; }

    public DateOnly Fecha { get; set; }

    public TimeOnly Hora { get; set; }

    public string Turno { get; set; } = null!;

    [DefaultValue("Pendiente")]
    public string Estado { get; set; } = "Pendiente";

    [ForeignKey("IdEstacion")]
    public virtual Estacione IdEstacionNavigation { get; set; } = null!;

    [ForeignKey("IdUsuario")]
    public virtual RegistroUsuario IdUsuarioNavigation { get; set; } = null!;
}
