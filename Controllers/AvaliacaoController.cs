using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Controllers
{
    [Route("api/avaliacao")]
    [ApiController]
    public class AvaliacaoController : ControllerBase
    {
        private readonly IAvaliacaoRepository _avaliacaoRepository;

        public AvaliacaoController(IAvaliacaoRepository avaliacaoRepository)
        {
            _avaliacaoRepository = avaliacaoRepository;
        }

        [HttpGet]
        public IActionResult ListarTodos()
        {
            var lista = _avaliacaoRepository.ListarTodos().Select(ParaResposta);
            return Ok(lista);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Cadastrar(AvaliacaoDTO dto)
        {
            if (dto.Nota < 0 || dto.Nota > 10)
                return BadRequest(new { mensagem = "Nota deve estar entre 0 e 10." });

            Avaliacao avaliacao = ParaModel(dto);
            _avaliacaoRepository.Cadastrar(avaliacao);
            return StatusCode(201, ParaResposta(avaliacao));
        }

        [HttpDelete("{usuarioId}/{filmeId}")]
        [Authorize(Roles = "ADMIN")]
        public IActionResult Deletar(Guid usuarioId, Guid filmeId)
        {
            if (_avaliacaoRepository.BuscarPorId(usuarioId, filmeId) == null)
                return NotFound(new { mensagem = "Avaliação não encontrada." });

            try
            {
                _avaliacaoRepository.Deletar(usuarioId, filmeId);
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensagem = "Não foi possível remover a avaliação." });
            }

            return NoContent();
        }

        private static Avaliacao ParaModel(AvaliacaoDTO dto) => new()
        {
            UsuarioId = dto.UsuarioId,
            FilmeId = dto.FilmeId,
            Nota = dto.Nota
        };

        private static AvaliacaoDTO ParaResposta(Avaliacao f) => new()
        {
            UsuarioId = f.UsuarioId,
            FilmeId = f.FilmeId,
            Nota = f.Nota
        };
    }
}
