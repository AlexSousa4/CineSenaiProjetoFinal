public class AvaliacaoCadastroDTO
{
    public decimal Nota { get; set; }
    public string? Comentario { get; set; }
}

public class AvaliacaoRespostaDTO
{
    public int Id { get; set; }
    public decimal Nota { get; set; }
    public string? Comentario { get; set; }
    public string UsuarioNome { get; set; } = null!;
    public DateTime CriadoEm { get; set; }
}