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
                .Include(r => r.ReservaAssento)
                .Include(r => r.Sessao).ThenInclude(s => s.Filme)
                .Include(r => r.Sessao).ThenInclude(s => s.Filme);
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

        public Reserva Cadastrar(Guid usuarioId, Guid sessaoId, decimal preco, List<Guid>  assentoIds)
        {
            var reserva = new Reserva
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                SessaoId = sessaoId,
                Status = "ATIVA",
                PrecoUnitario = preco,
                CriadoEm = DateTime.UtcNow
            };

            var assentos = _context.ReservaAssento.Where(a => assentoIds.Contains(a.ReservaId)).ToList();
            foreach (var assento in assentos)
                reserva.ReservaAssento.Add(assento);

            _context.Reserva.Add(reserva);
            _context.SaveChanges();

            return reserva;
        }

        public void Cancelar(Guid id)
        {
            Reserva? encontrada = _context.Reserva.Find(id);
            if (encontrada != null)
            {
                encontrada.Status = "CANCELADA";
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
