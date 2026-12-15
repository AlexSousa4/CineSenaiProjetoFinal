using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Sala
{
    public int IdSala { get; set; }

    public string NomeSala { get; set; } = null!;

    public int Fileiras { get; set; }

    public int  AssentosPorFileira { get; set; }

    public int TotalAssentos { get; set; }

    public virtual ICollection<Assento> Assento { get; set; } = new List<Assento>();

    public virtual ICollection<Sessao> Sessao { get; set; } = new List<Sessao>();
}
