using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    /// <summary>Implementa o CRUD de usuário usando o Entity Framework.</summary>
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly CineSenaiContext _context;

        public UsuarioRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // SELECT * FROM usuarios
        public List<Usuario> ListarTodos()
        {
            return _context.Usuario.ToList();
        }

        // SELECT * FROM usuarios WHERE id = @id
        public Usuario? BuscarPorId(Guid id)
        {
            return _context.Usuario.Find(id);
        }

        public Usuario? BuscarPorEmail(string email)
        {
            return _context.Usuario.FirstOrDefault(u => u.EmailUsuario == email);
        }

        // Busca pelo e-mail e confere a senha (simples; ideal: hash)
        public Usuario? Autenticar(string email, string senha)
        {
            Usuario? usuario = BuscarPorEmail(email);
            if (usuario == null) return null;
            return usuario.SenhaUsuario == senha ? usuario : null;
        }

        // INSERT INTO usuarios
        public void Cadastrar(Usuario usuario, string senha)
        {
            usuario.Id = Guid.NewGuid();
            usuario.CriadoEm = DateTime.Now;
            usuario.SenhaUsuario = senha;
            usuario.Cargo ??= "USUARIO";

            _context.Usuario.Add(usuario);
            _context.SaveChanges();
        }

        // UPDATE usuarios SET ... WHERE id = @id
        public void Atualizar(Guid id, Usuario usuario, string senha)
        {
            Usuario? encontrado = _context.Usuario.Find(id);

            if (encontrado != null)
            {
                encontrado.NomeUsuario = usuario.NomeUsuario;
                encontrado.EmailUsuario = usuario.EmailUsuario;
                if (!string.IsNullOrWhiteSpace(usuario.Cargo))
                    encontrado.Cargo = usuario.Cargo;
                if (!string.IsNullOrWhiteSpace(senha))
                    encontrado.SenhaUsuario = senha;

                _context.SaveChanges();
            }
        }

        // DELETE FROM usuarios WHERE id = @id
        public void Deletar(Guid id)
        {
            Usuario? encontrado = _context.Usuario.Find(id);

            if (encontrado != null)
            {
                _context.Usuario.Remove(encontrado);
                _context.SaveChanges();
            }
        }
    }
}
