using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface ISessaoRepository
    {
        List<Sessoes> ListarTodos();
        Sessoes? BuscarPorId(Guid id);
        void Cadastrar(Sessoes sessao);
        void Atualizar(Guid id, Sessoes sessoes);
        void Deletar(Guid id);
    }
}
