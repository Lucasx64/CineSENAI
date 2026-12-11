using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface IReservaRepository
    {
        List<Reserva> ListarPorUsuario(Guid usuarioId);
        List<Reserva> ListarTodos();
        Reserva? BuscarPorId(Guid id);
        Reserva Cadastrar(Guid usuarioId, Guid sessaoId, decimal preco, List<Guid> assentoIds);
        void Cancelar(Guid id);
    }
}
