using System;
using System.Collections.Generic;

namespace API_CINESENAI.Models;

public partial class Usuario
{
    public Guid IdUsuario { get; set; }

    public string NomeUsuario { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public string Cargo { get; set; } = null!;

    public DateTime CriadoEm { get; set; }

    public virtual ICollection<Avaliacao> Avaliacao { get; set; } = new List<Avaliacao>();

    public virtual ICollection<Reserva> Reserva { get; set; } = new List<Reserva>();
}
