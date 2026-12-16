using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Controllers
{
    [Route("api/reserva")]
    [ApiController]
    [Authorize]
    public class ReservaController : ControllerBase
    {
        private readonly IReservaRepository _reservaRepository;
        private readonly ISessoesRepository _sessaoRepository;

        public ReservaController(IReservaRepository reservaRepository, ISessoesRepository sessaoRepository)
        {
            _reservaRepository = reservaRepository;
            _sessaoRepository = sessaoRepository;
        }

        // Id do usuário logado (claim "id" do token)
        private Guid UsuarioLogadoId => Guid.Parse(User.FindFirst("id")!.Value);

        // POST api/reserva
        [HttpPost]
        public IActionResult Cadastrar(ReservaCadastroDTO dto)
        {
            var sessao = _sessaoRepository.BuscarPorId(dto.SessaoId);
            if (sessao == null)
                return NotFound(new { mensagem = "Sessão não encontrada." });

            if (dto.AssentoIds == null || dto.AssentoIds.Count == 0)
                return BadRequest(new { mensagem = "Selecione ao menos um assento." });

            var reserva = _reservaRepository.Cadastrar(UsuarioLogadoId, dto.SessaoId, sessao.Preco, dto.AssentoIds);
            return StatusCode(201, ParaResposta(reserva));
        }

        // GET api/reserva/minhas
        [HttpGet("minhas")]
        public IActionResult ListarMinhas()
        {
            var lista = _reservaRepository.ListarPorUsuario(UsuarioLogadoId).Select(ParaResposta);
            return Ok(lista);
        }

        // GET api/reserva (admin)
        [HttpGet]
        [Authorize(Roles = "ADMIN")]
        public IActionResult ListarTodas()
        {
            var lista = _reservaRepository.ListarTodos().Select(ParaResposta);
            return Ok(lista);
        }

        // DELETE api/reserva/{id}  (cancela, não apaga)
        [HttpDelete("{id}")]
        public IActionResult Cancelar(Guid id)
        {
            Reserva? reserva = _reservaRepository.BuscarPorId(id);

            if (reserva == null)
                return NotFound(new { mensagem = "Reserva não encontrada." });

            // Só o dono da reserva ou um ADMIN pode cancelar
            if (reserva.UsuarioId != UsuarioLogadoId && !User.IsInRole("ADMIN"))
                return StatusCode(403, new { mensagem = "Acesso negado." });

            _reservaRepository.Cancelar(id);
            return NoContent();
        }

        private static ReservaRespostaDTO ParaResposta(Reserva r) => new()
        {
            Id = r.Id,
            Status = r.Status,
            CriadoEm = r.CriadoEm,
            PrecoUnitario = r.PrecoUnitario,
            SessaoId = r.SessaoId,
            UsuarioId = r.UsuarioId,
            Assentos = r.ReservaAssento?.Select(ra => new ReservaAssentoDTO
            {
                Id = ra.AssentoId,
                Fileira = ra.Assento?.Fileira ?? string.Empty,
                Numero = ra.Assento?.Numero ?? 0
            }).ToList() ?? new List<ReservaAssentoDTO>()
        };
    }
}
