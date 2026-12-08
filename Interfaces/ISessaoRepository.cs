using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface ISessaoRepository
    {
        List<Sessoes> ListarTodasSessoes();

        Sessoes? BuscarFilmePorID(Guid id);
        Sessoes? BuscarSessaoPorID(Guid id);

        Sessoes? InicioFilme(DateTime inicio);

        Sessoes? FinalFilme(DateTime fim);

        Sessoes? Preco(decimal preco);

        
    }
}
