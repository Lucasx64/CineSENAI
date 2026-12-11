using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    /// <summary>Contrato do CRUD de usuário: diz O QUE existe, sem implementar.</summary>
    public interface IUsuarioRepository
    {
        List<Usuario> ListarTodos();

        Usuario? BuscarPorId(Guid id);

        Usuario? BuscarPorEmail(string email);

        Usuario? Autenticar(string email, string senha);

        void Cadastrar(Usuario usuario, string senha);

        void Atualizar(Guid id, Usuario usuario, string senha);

        void Deletar(Guid id);
    }
}
