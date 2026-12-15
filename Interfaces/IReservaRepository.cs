using API_CINESENAI.DTO;
using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface IReservasRepository
    {
        List<Reserva> ListarTodos();

        Reserva? BuscarPorId(Guid id);

        void Cadastrar(Guid usuarioId, Reserva reserva);

        void Deletar(Guid id);
        object Cadastrar(Guid usuarioId, ReservaDTO.ReservaCadastroDTO dto);
    }
}
