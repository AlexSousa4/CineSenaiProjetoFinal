using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Assento
{
    public int IdAssento { get; set; }

    public int IdSala { get; set; }

    public string Fileira { get; set; } = null!;

    public int Numero { get; set; }

    public virtual Sala IdSalaNavigation { get; set; } = null!;

    public virtual ICollection<ReservaAssento> ReservaAssento { get; set; } = new List<ReservaAssento>();
}
