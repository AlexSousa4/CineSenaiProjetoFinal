using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Repositories
{
    public class SessaoRepository : ISessaoRepository
    {
        private readonly CineSenaiContext _context;

        public SessaoRepository(CineSenaiContext context)
        {
            _context = context;
        }

        public void Atualizar(int id, Filme filme)
        {
           
        }

        public Sessao BuscarAssentos(Assento assentos)
        {
            throw new NotImplementedException();
        }

        public Sessao? BuscarFilmePorID(Guid id)
        {
            return _context.BuscarFilmePorID(id);
        }

        public Sessao BuscarSessaoPorID(Guid id)
        {
            return _context.BuscarSessaoPorID(id);
        }

        public void CriarSessao(Filme id, Sala idSala, Sessao inicioSessao, Sessao fimSessao, Sessao preco)
        {
            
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
