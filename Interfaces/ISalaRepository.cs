using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface ISalaRepository
    {
        List<Sala> ListarTodas();

        Sala? BuscarPorId(int id);

        Sala? BuscarPorNome(string nome);

        bool TemSessoes(int id);

        void Cadastrar(Sala sala);

        void Deletar(int id);
    }
}
