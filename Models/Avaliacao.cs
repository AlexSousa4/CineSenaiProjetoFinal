using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Avaliacao
{
    public int IdAvaliacao { get; set; }

    public int IdUsuario { get; set; }

    public int IdFilme { get; set; }

    public decimal Nota { get; set; }

    public string? Comentario { get; set; }

    public DateTime CriadoEm { get; set; }

    public virtual Filme IdFilmeNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
