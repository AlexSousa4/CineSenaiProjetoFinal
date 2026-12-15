using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Assento
{
    public int IdAssento { get; set; }

    public Guid IdSala { get; set; }

    public string Fileira { get; set; } = null!;

    public byte Numero { get; set; }

    public virtual Sala IdSalaNavigation { get; set; } = null!;

    public virtual ICollection<ReservaAssento> ReservaAssento { get; set; } = new List<ReservaAssento>();
}
