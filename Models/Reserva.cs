using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Reserva
{
    public int ReservaId { get; set; }

    public int IdSessao { get; set; }

    public Guid IdUsuario { get; set; }

    public string Status { get; set; } = null!;

    public decimal PrecoTotal { get; set; }

    public DateTime CriadoEm { get; set; }

    public virtual Sessao IdSessaoNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<ReservaAssento> ReservaAssento { get; set; } = new List<ReservaAssento>();
}
