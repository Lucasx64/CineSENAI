using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface IAvaliacaoRepository
    {
        List<Avaliacao> ListarTodos();
        Avaliacao? BuscarPorId(Guid usuarioId, Guid filmeId);
        void Cadastrar(Avaliacao avaliacao);
        void Deletar(Guid usuarioId, Guid filmeId);
    }
}
