using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface ISessaoRepository
    {
        List<Sessao> ListarTodasSessoes();

        Sessao? BuscarFilmePorID(Guid id);
        Sessao BuscarSessaoPorID(Guid id);

        Sessao BuscarAssentos(Assento assento);

        void CriarSessoes (Filme id, Sala idSala, Sessao inicioSessao, Sessao fimSessao, Sessao preco );

        void Atualizar(int id, Filme filme);

        void DeletarSessao(int id);

        
    }
}
