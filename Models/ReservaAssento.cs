using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class ReservaAssento
{
    public int IdReservaAssento { get; set; }

    public int IdReserva { get; set; }

    public Guid IdAssento { get; set; }

    public virtual Assento IdAssentoNavigation { get; set; } = null!;

    public virtual Reserva IdReservaNavigation { get; set; } = null!;
}
