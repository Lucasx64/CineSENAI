using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface ISessaoRepository
    {
        List<Sessoes> ListarTodos();
        Sessoes? BuscarPorId(Guid id);
        List<Assentos> AssentosDaSala(Guid salaId);
        List<Guid> AssentosOcupados(Guid sessaoId);
        void Cadastrar(Sessoes sessao);
        void Atualizar(Guid id, Sessoes sessoes);
        void Deletar(Guid id);
        IEnumerable<object> ReservaAssento(Guid salaId);
    }
}
