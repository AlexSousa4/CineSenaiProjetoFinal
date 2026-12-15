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
        public List<Assento> AssentosDaSala(Guid salaId)
        {
            return _context.Assento
                .Where(a => a.IdSala == salaId)
                .OrderBy(a => a.Fileira).ThenBy(a => a.Numero)
                .ToList();
        }

        public List<Guid> AssentosOcupados(Guid sessaoId)
        {
            return _context.Reserva
                 .Where(r => r.IdSessao == sessaoId && r.Status == "ATIVA")
                 .SelectMany(r => r.ReservaAssento.Select(a => a.IdAssento))
                 .ToList();
        }

        public Sessao? BuscarPorId(Guid id)
        {
            return _context.Sessao
            .Include(s => s.IdFilme)
            .Include(s => s.IdSala)
            .FirstOrDefault(s => s.IdSala == id);
        }

        public void Cadastrar(Sessao sessao)
        {
            sessao.IdSala = Guid.NewGuid();

            _context.Sessao.Add(sessao);
            _context.SaveChanges();
        }

        public void Deletar(Guid id)
        {
            Sessao? encontrada = _context.Sessao.Find(id);

            if (encontrada != null)
            {
                _context.Sessao.Remove(encontrada);
                _context.SaveChanges();
            }
        }

        public List<Sessao> Listar(DateTime? data, Guid? filmeId)
        {
            var consulta = _context.Sessao
                .Include(s => s.IdFilme)
                .Include(s => s.IdSala)
                .AsQueryable();

            if (data != null)
            {
                DateTime dia = data.Value.Date;
                consulta = consulta.Where(s => s.Inicio >= dia && s.Inicio < dia.AddDays(1));
            }

            if (filmeId != null)
                consulta = consulta.Where(s => s.IdFilme == filmeId);

            return consulta.OrderBy(s => s.Inicio).ToList();
        }

        public bool TemConflito(Guid salaId, DateTime inicio, DateTime fim)
        {
            return _context.Sessao.Any(s => s.IdSala == salaId && s.Inicio < fim && s.Fim > inicio);
        }

        public bool TemReservas(Guid id)
        {
            return _context.Reserva.Any(r => r.IdSessao == id);
        }
    }
}
