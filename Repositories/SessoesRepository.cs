using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    public class SessoesRepository : ISessoesRepository
    {
        private readonly CineSenaiContext _context;

        public SessoesRepository(CineSenaiContext context)
        {
            _context = context;
        }
        public void Atualizar(Guid id, Sessoes sessoes)
        {
            Sessoes? encontrado = _context.Sessoes.Find(id);

            if (encontrado != null)
            {
                encontrado.Inicio = sessoes.Inicio;
                encontrado.Fim = sessoes.Fim;
                encontrado.Preco = sessoes.Preco;
                _context.SaveChanges();
            }
        }

        public Sessoes? BuscarPorId(Guid id)
        {
            return _context.Sessoes.Find(id);
        }

        public void Cadastrar(Sessoes sessao)
        {
            sessao.Id = Guid.NewGuid(); // o banco não gera o id sozinho

            _context.Sessoes.Add(sessao);
            _context.SaveChanges();
        }

        public void Deletar(Guid id)
        {
            Sessoes? encontrado = _context.Sessoes.Find(id);

            if (encontrado != null)
            {
                _context.Sessoes.Remove(encontrado);
                _context.SaveChanges();
            }
        }

        public List<Sessoes> ListarTodos()
        {
            return _context.Sessoes.ToList();
        }
    }
}
