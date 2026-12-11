using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    public class SalaRepository : ISalaRepository
    {
        private readonly CineSenaiContext _context;

        public SalaRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // SELECT * FROM salas ORDER BY nome
        public List<Sala> ListarTodas()
        {
            return _context.Sala.OrderBy(s => s.NomeSala).ToList();
        }


        // SELECT * FROM salas WHERE id = @id
        public Sala? BuscarPorId(int id)
        {
            return _context.Sala.Find(id);
        }

        public Sala? BuscarPorNome(string nome)
        {
            return _context.Sala.FirstOrDefault(s => s.NomeSala == nome);
        }

        // Existe alguma sessão nessa sala?
        public bool TemSessoes(int id)
        {
            return _context.Sessao.Any(s => s.IdSala == id);
        }

        // INSERT INTO salas + INSERT INTO assentos (um por lugar)
        public void Cadastrar(Sala sala)
        {
            sala.IdSala = new();
            sala.TotalAssentos = (short)(sala.Fileiras * sala.AssentosPorFileira);

            // Gera os assentos: fileiras A, B, C... e números 1, 2, 3...
            for (int f = 0; f < sala.Fileiras; f++)
            {
                for (int n = 1; n <= sala.AssentosPorFileira; n++)
                {
                    sala.Assento.Add(new Assento
                    {
                        IdSala = new(),
                        Fileira = ((char)('A' + f)).ToString(),
                        Numero = (byte)n
                    });
                }
            }

            _context.Sala.Add(sala);
            _context.SaveChanges(); // grava a sala e todos os assentos de uma vez
        }

        // DELETE FROM salas WHERE id = @id (os assentos saem junto, em cascata no banco)
        public void Deletar(int id)
        {
            Sala? encontrada = _context.Sala.Find(id);

            if (encontrada != null)
            {
                _context.Sala.Remove(encontrada);
                _context.SaveChanges();
            }
        }

    }
}
