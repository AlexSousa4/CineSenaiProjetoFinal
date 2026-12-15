using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    /// <summary>Contrato das sessões e dos assentos de cada sessão.</summary>
    public interface ISessaoRepository
    {
        List<Sessao> Listar(DateTime? data, Guid? filmeId);

        Sessao? BuscarPorId(Guid id);

        bool TemConflito(Guid salaId, DateTime inicio, DateTime fim);

        bool TemReservas(Guid id);

        List<Assento> AssentosDaSala(Guid salaId);

        List<Guid> AssentosOcupados(Guid sessaoId);

        void Cadastrar(Sessao sessao);

        void Deletar(Guid id);
    }
}