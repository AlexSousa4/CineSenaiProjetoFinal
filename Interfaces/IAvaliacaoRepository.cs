using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface IAvaliacaoRepository
    {
        List<Avaliacao> ListarPorFilme(Guid filmeId);
        bool FilmeExiste(Guid filmeId);
        bool UsuarioJaAvaliou(Guid filmeId, Guid usuarioId);
        void Cadastrar(Avaliacao avaliacao);
    }
}