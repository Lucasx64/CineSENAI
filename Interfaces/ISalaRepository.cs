using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface ISalaRepository
    {
       
      
            List<Salas> ListarTodos();

            Salas? BuscarPorId(Guid id);

            void Cadastrar(Salas salas);

            void Atualizar(Guid id, Salas salas);

            void Deletar(Guid id);

          
       
    }
    
}
