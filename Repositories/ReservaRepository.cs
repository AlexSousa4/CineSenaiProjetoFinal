using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Identity;

namespace API_CINESENAI.Repositories
{
    public class ReservaRepository : IReservasRepository
    {

        private readonly CineSenaiContext _context;

        public ReservaRepository(CineSenaiContext context)
        {
            _context = context;
        }

        public Reserva? BuscarPorId(string id)
        {
            return _context.Reserva.Find(id);
        }

        public void Cadastrar(Reserva reserva)
        {
            reserva.ReservaId = Guid.NewGuid();

            _context.Reserva.Add(reserva);
            _context.SaveChanges();
        }

        public void Deletar(string id)
        {
            Reserva? encontrado = _context.Reserva.Find(id);
            if(encontrado != null )
            {
                _context.Reservas.Remove(encontrado);
                _context.SaveChanges();
            }
        }

        public List<Reservas> ListarTodos()
        {
            return _context.Reservas.ToList();
        }
    }
}
