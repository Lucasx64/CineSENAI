using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using API_CINESENAI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Controllers
{
    [Route("api/sessoes")]
    [ApiController]
    public class SessoesController : ControllerBase
    {
        private readonly ISessoesRepository _sessoesRepository;
        private readonly IWebHostEnvironment _ambiente; // para achar a pasta wwwroot

        public SessoesController(ISessoesRepository sessoesRepository, IWebHostEnvironment ambiente)
        {
            _sessoesRepository = sessoesRepository;
            _ambiente = ambiente;
        }

        // GET api/filmes
        [HttpGet]
        public IActionResult ListarTodos()
        {
            var lista = _sessoesRepository.ListarTodos().Select(ParaResposta);
            return Ok(lista); // 200
        }

        // GET api/filmes/{id}
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            Sessoes? sessoes = _sessoesRepository.BuscarPorId(id);

            if (sessoes == null)
                return NotFound(new { mensagem = "Sessoes não encontrada." }); // 404

            return Ok(ParaResposta(sessoes));
        }
        // POST api/filmes
        [HttpPost]
        public IActionResult Cadastrar(SessoesDTO dto)
        {

           Sessoes sessoes = ParaModel(dto);

            _sessoesRepository.Cadastrar(sessoes);
            return StatusCode(201, ParaResposta(sessoes)); // 201 + filme criado
        }
        // PUT api/filmes/{id}
        [HttpPut("{id}")]
        public IActionResult Atualizar(Guid id, SessoesDTO dto)
        {
            if (_sessoesRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Sessoe não encontrada." });

            _sessoesRepository.Atualizar(id, ParaModel(dto));
            return Ok(ParaResposta(_sessoesRepository.BuscarPorId(id)!)); // 200 + sala atualizada
        }

        // DELETE api/filmes/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")] // só ADMIN pode apagar
        public IActionResult Deletar(Guid id)
        {
            if (_sessoesRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Sessoe não encontrada." });

            try
            {
                _sessoesRepository.Deletar(id);
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensagem = "Sessoes possui assentos cadastrados." }); // 409
            }

            return NoContent(); // 204
        }



        private static Sessoes ParaModel(SessoesDTO dto) => new()
        {
            Inicio = dto.Inicio,
            Fim = dto.Fim,
            Preco = dto.Preco,
            FilmeId = dto.FilmeId,
            SalaId = dto.SalaId
   
        };



        // Model → DTO de resposta (sem as listas de avaliações e sessões)
        private static SessoesDTO ParaResposta(Sessoes f) => new()
        {
            Inicio = f.Inicio,
            Fim = f.Fim,
            Preco = f.Preco,

        };
    }
}
