using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using static System.Net.WebRequestMethods;

namespace API_CINESENAI.Repositories
{
    public class SalaRepository : ISalaRepository
    {
        private readonly CineSenaiContext _context;

        public SalaRepository(CineSenaiContext context)
        {
            _context = context;
        }

        public void Atualizar(Guid id, Salas salas)
        {
            Salas? encontrado = _context.Salas.Find(id);

            if (encontrado != null)
            {
                encontrado.AssentosPorFileira = salas.AssentosPorFileira;
                encontrado.Id= salas.Id;
                encontrado.Nome = salas.Nome;
                encontrado.Fileiras = salas.Fileiras;
                encontrado.AssentosPorFileira = salas.AssentosPorFileira;
                _context.SaveChanges();
            }
        }
        public Salas? BuscarPorId(Guid id)
        {
            return _context.Salas.Find(id);
        }

        public void Cadastrar(Salas salas)
        {
            salas.Id = Guid.NewGuid(); // o banco não gera o id sozinho

            _context.Salas.Add(salas);
            _context.SaveChanges();
        }

        public void Deletar(Guid id)
        
        {
            Salas? encontrado = _context.Salas.Find(id);

            if (encontrado != null)
            {
                _context.Salas.Remove(encontrado);
                _context.SaveChanges();
            }
        }

        public List<Salas> ListarTodos()
        {
            return _context.Salas.ToList();
        }
    }
}
