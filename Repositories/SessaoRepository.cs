using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    public class SessaoRepository : ISessaoRepository
    {
        public void Atualizar(int id, Filme filme)
        {
            throw new NotImplementedException();
        }

        public Sessao BuscarAssentos(Assento assentos)
        {
            throw new NotImplementedException();
        }

        public Sessao? BuscarFilmePorID(Guid id)
        {
            throw new NotImplementedException();
        }

        public Sessao BuscarSessaoPorID(Guid id)
        {
            throw new NotImplementedException();
        }

        public void CriarSessoes(Filme id, Sala idSala, Sessao inicioSessao, Sessao fimSessao, Sessao preco)
        {
            throw new NotImplementedException();
        }

        public void DeletarSessao(int id)
        {
            throw new NotImplementedException();
        }

        public List<Sessao> ListarTodasSessoes()
        {
            throw new NotImplementedException();
        }
    }
}
