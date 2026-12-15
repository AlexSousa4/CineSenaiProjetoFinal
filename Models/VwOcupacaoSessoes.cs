using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class VwOcupacaoSessoes
{
    public Guid SessaoId { get; set; }

    public DateTime Inicio { get; set; }

    public string Filme { get; set; } = null!;

    public string Sala { get; set; } = null!;

    public decimal Preco { get; set; }

    public short? Capacidade { get; set; }

    public int? Vendidos { get; set; }
}
