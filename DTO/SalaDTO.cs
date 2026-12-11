namespace API_CINESENAI.DTO
{
    // ENTRADA: sem Id e sem TotalAssentos (a API calcula)
    public class SalaCadastroDTO
    {
        public string Nome { get; set; } = null!;
        public int Fileiras { get; set; }
        public int AssentosPorFileira { get; set; }
    }

    // SAÍDA: a sala sem as listas de assentos e sessões do Model
    public class SalaRespostaDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = null!;
        public int Fileiras { get; set; }
        public int AssentosPorFileira { get; set; }
        public int TotalAssentos { get; set; }
    }
}