using System;
using System.Collections.Generic;
using static System.Net.WebRequestMethods;

namespace API_CINESENAI.Models;

public partial class Avaliacao
{
    public int IdAvaliacao { get; set; }

    public Guid UsuarioId { get; set; }

    public Guid FilmeId { get; set; }

    public byte Nota { get; set; }

    public string? Comentario { get; set; }

    public DateTime CriadoEm { get; set; }

    public virtual Filme IdFilmeNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}