using API_CINESENAI.Models;

namespace API_CINESENAI.DTO
{
    // SAÍDA de /api/sessoes/{id}/assentos: "Disponivel" não existe no banco
    public class AssentoDTO
    {
        public Guid Id { get; set; }
        public string Fileira { get; set; } = null!;
        public byte Numero { get; set; }
        public bool Disponivel { get; set; }

        // Converte a sessão do banco para o JSON que o front espera
        public static SessaoCompletaDTO ParaResposta(Sessao s) => new()
        {
            Id = s.IdSessao,
            Inicio = DateTime.SpecifyKind(s.Inicio, DateTimeKind.Utc), // sai com Z no JSON
            Fim = DateTime.SpecifyKind(s.Fim, DateTimeKind.Utc),
            Preco = s.Preco,
            Filme = new FilmeRespostaDTO
            {
                Id = s.Filme.Id,
                Titulo = s.Filme.Titulo,
                Genero = s.Filme.Genero,
                DuracaoMinutos = s.Filme.DuracaoMinutos,
                Descricao = s.Filme.Descricao,
                UrlPoster = s.Filme.UrlPoster
            },
            Sala = new SalaRespostaDTO
            {
                Id = s.Sala.Id,
                Nome = s.Sala.Nome,
                Fileiras = s.Sala.Fileiras,
                AssentosPorFileira = s.Sala.AssentosPorFileira,
                TotalAssentos = s.Sala.TotalAssentos
            }
        };
    }

}

