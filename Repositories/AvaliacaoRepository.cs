using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    public class AvaliacaoRepository : IAvaliacaoRepository
    {
        private readonly CineSenaiContext _context;
        public AvaliacaoRepository(CineSenaiContext context)
        {
            _context = context;
        }

        public Avaliacao? BuscarPorId(Guid usuarioId, Guid filmeId)
        {
            return _context.Avaliacao.Find(usuarioId, filmeId);
        }

        public void Cadastrar(Avaliacao avaliacao)
        {
            avaliacao.CriadoEm = DateTime.UtcNow;
            var existente = _context.Avaliacao.Find(avaliacao.UsuarioId, avaliacao.FilmeId);
            if (existente == null)
            {
                _context.Avaliacao.Add(avaliacao);
            }
            else
            {
                existente.Nota = avaliacao.Nota;
                existente.CriadoEm = avaliacao.CriadoEm;
            }
            _context.SaveChanges();
        }

        public void Deletar(Guid usuarioId, Guid filmeId)
        {
            Avaliacao? encontrado = _context.Avaliacao.Find(usuarioId, filmeId);

            if (encontrado != null)
            {
                _context.Avaliacao.Remove(encontrado);
                _context.SaveChanges();
            }
        }

        public List<Avaliacao> ListarTodos()
        {
            return _context.Avaliacao.ToList();
        }
    }
}
