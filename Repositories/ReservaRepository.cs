using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Repositories
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly CineSenaiContext _context;

        public ReservaRepository(CineSenaiContext context)
        {
            _context = context;
        }

        private IQueryable<Reserva> ConsultaCompleta()
        {
            return _context.Reserva
                .Include(r => r.Usuario)
                .Include(r => r.ReservaAssento).ThenInclude(ra => ra.Assento)
                .Include(r => r.Sessao).ThenInclude(s => s.Filme)
                .Include(r => r.Sessao).ThenInclude(s => s.Sala);
        }

        public List<Reserva> ListarPorUsuario(Guid usuarioId)
        {
            return ConsultaCompleta()
                .Where(r => r.UsuarioId == usuarioId)
                .OrderByDescending(r => r.CriadoEm)
                .ToList();
        }

        public Reserva? BuscarPorId(Guid id)
        {
            return ConsultaCompleta().FirstOrDefault(r => r.Id == id);
        }

        public Reserva Cadastrar(Guid usuarioId, Guid sessaoId, decimal preco, List<Guid> assentoIds)
        {
            var sessao = _context.Sessoes.FirstOrDefault(s => s.Id == sessaoId)
                ?? throw new InvalidOperationException("Sessão não encontrada.");

            var assentos = _context.Assento
                .Where(a => a.SalaId == sessao.SalaId && assentoIds.Contains(a.Id))
                .ToList();

            if (assentos.Count != assentoIds.Count)
                throw new InvalidOperationException("Um ou mais assentos são inválidos para a sala da sessão.");

            var reserva = new Reserva
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                SessaoId = sessaoId,
                Status = "pendente",
                PrecoUnitario = preco,
                CriadoEm = DateTime.UtcNow
            };

            foreach (var assento in assentos)
            {
                reserva.ReservaAssento.Add(new ReservaAssento
                {
                    ReservaId = reserva.Id,
                    AssentoId = assento.Id,
                    SalaId = sessao.SalaId,
                    SessaoId = sessaoId,
                    Status = reserva.Status,
                    CriadoEm = DateTime.UtcNow
                });
            }

            _context.Reserva.Add(reserva);
            _context.SaveChanges();

            return ConsultaCompleta().First(r => r.Id == reserva.Id);
        }

        public void Cancelar(Guid id)
        {
            Reserva? encontrada = _context.Reserva
                .Include(r => r.ReservaAssento)
                .FirstOrDefault(r => r.Id == id);

            if (encontrada != null)
            {
                encontrada.Status = "cancelada";
                foreach (var ra in encontrada.ReservaAssento)
                    ra.Status = "cancelada";
                _context.SaveChanges();
            }
        }

        public List<Reserva> ListarTodos()
        {
            return ConsultaCompleta()
                .OrderByDescending(r => r.CriadoEm)
                .ToList();
        }
    }
}
