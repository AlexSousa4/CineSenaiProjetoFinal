using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Sessao
{
    public Guid IdSessao { get; set; }

    public Guid IdFilme { get; set; }

    public Guid IdSala { get; set; }

    public DateTime Inicio { get; set; }

    public DateTime Fim { get; set; }

    public decimal Preco { get; set; }

    public virtual Filme IdFilmeNavigation { get; set; } = null!;

    public virtual Sala IdSalaNavigation { get; set; } = null!;

    public virtual ICollection<Reserva> Reserva { get; set; } = new List<Reserva>();
}
