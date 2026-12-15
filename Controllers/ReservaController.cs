using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using API_CINESENAI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static API_CINESENAI.DTO.ReservaDTO;

namespace API_CINESENAI.Controllers
{
    /// <summary>CRUD de usuário — use como modelo para os outros controllers.</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // todas as rotas pedem token, menos as marcadas com [AllowAnonymous]
    public class ReservaController : Controller
    {

        private readonly IReservaRepository _reservaRepository;

        public ReservaController(IReservaRepository reservasRepository)
        {
            _reservaRepository = reservasRepository;
        }

        // GET api/reserva
        [HttpGet]
        public IActionResult ListarTodos()
        {
            var lista = _reservaRepository.ListarTodos();
            return Ok(lista); // 200
        }

        [HttpGet("{}id")]
        public IActionResult BuscarPorId(string id)
        {
            Reserva? reserva = _reservaRepository.BuscarPorId(id);
            if(reserva == null)
            {
                return NotFound(new { mensagem = "reserva nao encontrada" });
            }

            return Ok(reserva);
        }


        [HttpPost]
        public IActionResult Cadastrar(ReservaCadastroDTO dto)
        {
            if (dto.AssentoIds == null || dto.AssentoIds.Count == 0)
                return BadRequest(new { mensagem = "Escolha pelo menos um assento." });

            // o usuário vem do token (claim "id")
            if (!Guid.TryParse(User.FindFirst("id")?.Value, out var usuarioId))
                return Unauthorized();

            try
            {
                var reserva = _reservaRepository.Cadastrar(usuarioId, dto);
                return StatusCode(201, reserva);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensagem = ex.Message });
            }
        }


        // Converte a entidade para o DTO de resposta (esconde a senha)
        private static UsuarioRespostaDTO ParaResposta(Usuario u) => new()
        {
            IdUsuario = u.IdUsuario,
            Nome = u.Nome,
            Email = u.Email,
        };

    }
}
