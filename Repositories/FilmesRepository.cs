using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Identity;

namespace API_CINESENAI.Repositories
{
    public class FilmesRepository : IFilmeRepository
    {
        private readonly CineSenaiContext _context;

        // Gera e confere o hash da senha (já vem no ASP.NET, sem pacote extra)
        private readonly PasswordHasher<Usuario> _hasher = new();

        public FilmesRepository(CineSenaiContext context)
        {
            _context = context;
        }


        public void Atualizar(Guid id, Filme filme)
        {
            Filme? encontrado = _context.Filme.Find(id);

            if (encontrado != null)
            {
                encontrado.NomeFilme = filme.NomeFilme;
                encontrado.Genero = filme.Genero;
                encontrado.Descricao = filme.Descricao;
                encontrado.DuracaoMinutos = filme.DuracaoMinutos;
                encontrado.UrlPoster = filme.UrlPoster;
       

                _context.SaveChanges();
            }
        }
        public Filme BuscarPorId(Guid id)
        {
            return _context.Filme.Find(id);
        }

        public void Cadastrar(Filme filme)
        {
            filme.IdFilme = Guid.NewGuid();


            _context.Filme.Add(filme);
            _context.SaveChanges();
        }

        public void Deletar(Guid id)
        {
            Filme? encontrado = _context.Filme.Find(id);

            if (encontrado != null)
            {
                _context.Filme.Remove(encontrado);
                _context.SaveChanges();
            }
        }
        public List<Filme> ListarTodos()
        {
            return _context.Filme.ToList();
        }
    }
}
