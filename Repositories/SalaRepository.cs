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

        public void Atualizar(Guid id, Sala salas)
        {
            Sala? encontrado = _context.Sala.Find(id);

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
        public Sala? BuscarPorId(Guid id)
        {
            return _context.Sala.Find(id);
        }

        public void Cadastrar(Sala salas)
        {
            salas.Id = Guid.NewGuid(); // o banco não gera o id sozinho

            _context.Sala.Add(salas);
            _context.SaveChanges();
        }

        public void Deletar(Guid id)
        
        {
            Sala? encontrado = _context.Sala.Find(id);

            if (encontrado != null)
            {
                _context.Sala.Remove(encontrado);
                _context.SaveChanges();
            }
        }

        public List<Sala> ListarTodos()
        {
            return _context.Sala.ToList();
        }
    }
}
