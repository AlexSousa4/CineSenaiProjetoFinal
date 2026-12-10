using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Filme
{
    public Guid IdFilme { get; set; }

    public string NomeFilme { get; set; } = null!;

    public string? Descricao { get; set; }

    public string ClassificacaoIndicativa { get; set; } = null!;

    public int DuracaoMinutos { get; set; }

    public string Genero { get; set; } = null!;

    public string? UrlPoster { get; set; }

    public virtual ICollection<Avaliacao> Avaliacao { get; set; } = new List<Avaliacao>();

    public virtual ICollection<Sessao> Sessao { get; set; } = new List<Sessao>();
}
