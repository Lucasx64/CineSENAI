using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    /// <summary>Implementa o CRUD de filmes usando o Entity Framework.</summary>
    public class FilmeRepository : IFilmeRepository
    {
        private readonly CineSenaiContext _context;

        public FilmeRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // SELECT * FROM filmes ORDER BY titulo
        public List<Filme> ListarTodos()
        {
            return _context.Filme.OrderBy(f => f.Titulo).ToList();
        }

        // SELECT * FROM filmes WHERE id = @id
        public Filme? BuscarPorId(Guid id)
        {
            return _context.Filme.Find(id);
        }

        // INSERT INTO filmes
        public void Cadastrar(Filme filme)
        {
            filme.Id = Guid.NewGuid();

            _context.Filme.Add(filme);
            _context.SaveChanges();
        }

        // UPDATE filmes SET ... WHERE id = @id
        public void Atualizar(Guid id, Filme filme)
        {
            Filme? encontrado = _context.Filme.Find(id);

            if (encontrado != null)
            {
                encontrado.Titulo = filme.Titulo;
                encontrado.GeneroFilme = filme.GeneroFilme;
                encontrado.DuracaoFilme = filme.DuracaoFilme;
                encontrado.Descricao = filme.Descricao;
                encontrado.NomeFilme = filme.NomeFilme ?? filme.Titulo;
                // UrlPoster é atualizado pelo endpoint de imagem

                _context.SaveChanges();
            }
        }

        // DELETE FROM filmes WHERE id = @id
        public void Deletar(Guid id)
        {
            Filme? encontrado = _context.Filme.Find(id);

            if (encontrado != null)
            {
                _context.Filme.Remove(encontrado);
                _context.SaveChanges();
            }
        }

        // UPDATE filmes SET url_poster = @urlPoster WHERE id = @id
        public void AtualizarPoster(Guid id, string? urlPoster)
        {
            Filme? encontrado = _context.Filme.Find(id);

            if (encontrado != null)
            {
                encontrado.UrlPoster = urlPoster;
                _context.SaveChanges();
            }
        }
    }
}
