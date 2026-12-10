using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Controllers
{
    [Route("api/sala")]
    [ApiController]
    public class SalaController : ControllerBase
    {
        private readonly ISalaRepository _salaRepository;
        private readonly IWebHostEnvironment _ambiente; // para achar a pasta wwwroot

        public SalaController(ISalaRepository salaRepository, IWebHostEnvironment ambiente)
        {
            _salaRepository = salaRepository;
            _ambiente = ambiente;
        }

        // GET api/filmes
        [HttpGet]
        public IActionResult ListarTodos()
        {
            var lista = _salaRepository.ListarTodos().Select(ParaResposta);
            return Ok(lista); // 200
        }

        // GET api/filmes/{id}
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            Salas? salas = _salaRepository.BuscarPorId(id);

            if (salas == null)
                return NotFound(new { mensagem = "Sala não encontrada." }); // 404

            return Ok(ParaResposta(salas));
        }

        // POST api/filmes
        [HttpPost]
        public IActionResult Cadastrar(SalaDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome) || dto.Fileiras <=0 || dto.AssentosPorFileira <= 0)
                return BadRequest(new { mensagem = "Preencha Nome, fileiras e Assentos por Fileira." }); // 400

            Salas salas = ParaModel(dto);

            _salaRepository.Cadastrar(salas);
            return StatusCode(201, ParaResposta(salas)); // 201 + filme criado
        }

        // PUT api/filmes/{id}
        [HttpPut("{id}")]
        public IActionResult Atualizar(Guid id, SalaDTO dto)
        {
            if (_salaRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Sala não encontrada." });

            if (string.IsNullOrWhiteSpace(dto.Nome) ||(dto.Fileiras) > 0 || dto.AssentosPorFileira <= 0)
                return BadRequest(new { mensagem = "Preencha Nome, Fileira e Assentos por Fileira." });

            _salaRepository.Atualizar(id, ParaModel(dto));
            return Ok(ParaResposta(_salaRepository.BuscarPorId(id)!)); // 200 + sala atualizada
        }

        // DELETE api/filmes/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")] // só ADMIN pode apagar
        public IActionResult Deletar(Guid id)
        {
            if (_salaRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Sala não encontrada." });

            try
            {
                _salaRepository.Deletar(id);
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensagem = "Sala possui assentos cadastrados." }); // 409
            }

            return NoContent(); // 204
        }

        

        // DTO de entrada → Model
        private static Salas ParaModel(SalaDTO dto) => new()
        {
            Id = dto.id,
            Nome = dto.Nome,
            Fileiras = dto.Fileiras,
            AssentosPorFileira = dto.AssentosPorFileira
        };

        // Model → DTO de resposta (sem as listas de avaliações e sessões)
        private static SalaDTO ParaResposta(Salas f) => new()
        {
            id = f.Id,
            Nome = f.Nome,
            Fileiras = f.Fileiras,
            AssentosPorFileira = f.AssentosPorFileira,

        };


    }
}
