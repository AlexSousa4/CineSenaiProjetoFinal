using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using API_CINESENAI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Controllers
{
    /// <summary>CRUD de usuário — use como modelo para os outros controllers.</summary>
    [Route("api/filmes")]
    [ApiController]
    [Authorize] // todas as rotas pedem token, menos as marcadas com [AllowAnonymous]
    public class FilmeController : Controller
    {
        private readonly IFilmeRepository _filmeRepository;
        private readonly IWebHostEnvironment _ambiente; // para achar a pasta wwwroot
        public FilmeController(IFilmeRepository filmeRepository, IWebHostEnvironment ambiente)
        {
            _filmeRepository = filmeRepository;
            _ambiente = ambiente;
        }

        // GET api/usuario
        [HttpGet]
        public IActionResult ListarTodos()
        {
            var lista = _filmeRepository.ListarTodos().Select(ParaResposta);
            return Ok(lista); // 200
        }

        // GET api/usuario/{id}
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            Filme? filme = _filmeRepository.BuscarPorId(id);

            if (filme == null)
                return NotFound(new { mensagem = "Usuário não encontrado." }); // 404

            return Ok(filme);
        }

        [HttpDelete]
        [Authorize(Roles = "ADMIN")]
        public IActionResult Deletar(Guid id) 
        {
           if(BuscarPorId(id) == null)
            {
                return NotFound(new { mensagem = "Usuário possui reservas ou avaliações." }); // 409
            }
            try
            {
                _filmeRepository.Deletar(id);
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensagem = "Usuário possui reservas ou avaliações." }); // 409
            }

            return NoContent();

        }

        [HttpPost]
        [Authorize (Roles = "ADIMIN")]
        public IActionResult Cadastrar(FilmeCadastroDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Titulo) || string.IsNullOrWhiteSpace(dto.Genero) || dto.DuracaoMinutos <= 0)
                return BadRequest(new { mensagem = "Preencha título, gênero e duração." }); // 400

            Filme filme = ParaModel(dto);

            _filmeRepository.Cadastrar(filme);
            return StatusCode(201, ParaResposta(filme)); // 201 + filme criado
        }

        

        // DTO de entrada → Model
        private static Filme ParaModel(FilmeCadastroDTO dto) => new()
        {
            NomeFilme = dto.Titulo,
            Genero = dto.Genero,
            DuracaoMinutos = (short)dto.DuracaoMinutos,
            Descricao = dto.Descricao,
            UrlPoster = dto.UrlPoster
        };

        // Model → DTO de resposta (sem as listas de avaliações e sessões)
        private static FilmeRespostaDTO ParaResposta(Filme f) => new()
        {
            Id = f.IdFilme,
            Titulo = f.NomeFilme,
            Genero = f.Genero,
            DuracaoMinutos = f.DuracaoMinutos,
            Descricao = f.Descricao,
            UrlPoster = f.UrlPoster
        };

    }

    }

