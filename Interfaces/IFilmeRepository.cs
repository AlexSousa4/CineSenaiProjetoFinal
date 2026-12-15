using API_CINESENAI.Models;
using static System.Net.WebRequestMethods;

namespace API_CINESENAI.Interfaces
{
    /// <summary>Contrato do CRUD de usuário: diz O QUE existe, sem implementar.</summary>
    public interface IFilmeRepository
    {
        List<Filme> ListarTodos();

        Filme? BuscarPorId(Guid id);

        void Atualizar(Guid id, Filme filme);

        void Deletar(Guid id);
        void Cadastrar(Filme filme);
    }
}
