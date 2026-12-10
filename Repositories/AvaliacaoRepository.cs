using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Repositories
{
    public class AvaliacaoRepository : IAvaliacaoRepository
    {
        private readonly CineSenaiContext _context;

        public AvaliacaoRepository(CineSenaiContext context)
        {
            _context = context;
        }

        public List<Avaliacao> ListarPorFilme(Guid filmeId)
        {
            return _context.Avaliacao
                .Include(a => a.IdUsuarioNavigation)
                .Where(a => a.IdFilme == filmeId)
                .OrderByDescending(a => a.CriadoEm) // mais recentes primeiro
                .ToList();
        }

        public bool FilmeExiste(Guid filmeId)
        {
            return _context.Filme.Any(f => f.IdFilme == filmeId);
        }

        public bool UsuarioJaAvaliou(Guid filmeId, Guid usuarioId)
        {
            return _context.Avaliacao.Any(a => a.IdFilme == filmeId && a.IdUsuario == usuarioId);
        }

        public void Cadastrar(Avaliacao avaliacao)
        {
            _context.Avaliacao.Add(avaliacao);
            _context.SaveChanges();

            // carrega o Usuario para a resposta poder mostrar o UsuarioNome
            _context.Entry(avaliacao).Reference(a => a.IdUsuarioNavigation).Load();
        }
    }
}