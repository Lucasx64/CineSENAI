using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface ISalaRepository
    {
       
      
            List<Sala> ListarTodos();

            Sala? BuscarPorId(Guid id);

            void Cadastrar(Sala salas);

            void Atualizar(Guid id, Sala salas);

            void Deletar(Guid id);

          
       
    }
    
}
