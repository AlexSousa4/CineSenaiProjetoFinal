using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_CINESENAI.Controllers
{
    [ApiController]
    [Route("api/filmes/{filmeId}/avaliacoes")]
    public class AvaliacaoController : ControllerBase
    {
        private readonly IAvaliacaoRepository _avaliacaoRepository;

        public AvaliacaoController(IAvaliacaoRepository avaliacaoRepository)
        {
            _avaliacaoRepository = avaliacaoRepository;
        }

        // GET /api/filmes/{filmeId}/avaliacoes  (público)
        [HttpGet]
        public IActionResult Listar(Guid filmeId)
        {
            var lista = _avaliacaoRepository.ListarPorFilme(filmeId)
                .Select(ParaResposta)
                .ToList();

            return Ok(lista); // 200
        }

        // POST /api/filmes/{filmeId}/avaliacoes  (logado)
        [Authorize]
        [HttpPost]
        public IActionResult Cadastrar(Guid filmeId, AvaliacaoCadastroDTO dto)
        {
            var claimId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            if (!Guid.TryParse(claimId, out var usuarioId))
                return Unauthorized();

            if (dto.Nota < 1 || dto.Nota > 5)
                return BadRequest(new { mensagem = "A nota deve ser de 1 a 5." }); // 400

            if (dto.Comentario != null && dto.Comentario.Length > 200)
                return BadRequest(new { mensagem = "O comentário deve ter no máximo 200 caracteres." }); // 400

            if (!_avaliacaoRepository.FilmeExiste(filmeId))
                return NotFound(new { mensagem = "Filme não encontrado." }); // 404

            if (_avaliacaoRepository.UsuarioJaAvaliou(filmeId, usuarioId))
                return Conflict(new { mensagem = "Você já avaliou este filme." }); // 409

            var avaliacao = new Avaliacao
            {
                // sem Id: o banco gera
                IdUsuario = usuarioId,
                IdFilme = filmeId,
                Nota = dto.Nota,
                Comentario = dto.Comentario,
                CriadoEm = DateTime.Now
            };

            _avaliacaoRepository.Cadastrar(avaliacao);

            return StatusCode(201, ParaResposta(avaliacao)); // 201
        }

        private static AvaliacaoRespostaDTO ParaResposta(Avaliacao a) => new()
        {
            Id = a.IdAvaliacao,
            Nota = a.Nota,
            Comentario = a.Comentario,
            UsuarioNome = a.IdUsuarioNavigation.NomeUsuario,
            CriadoEm = a.CriadoEm
        };
    }
}