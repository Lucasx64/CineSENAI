using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    /// <summary>Contrato do CRUD de filmes.</summary>
    public interface IFilmeRepository
    {
        List<Filme> ListarTodos();

        Filme? BuscarPorId(Guid id);

        void Cadastrar(Filme filme);

        void Atualizar(Guid id, Filme filme);

        void Deletar(Guid id);

        void AtualizarPoster(Guid id, string? urlPoster);
    }
}
