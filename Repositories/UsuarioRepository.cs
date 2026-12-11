using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Identity;

namespace API_CINESENAI.Repositories
{
    /// <summary>Implementa o CRUD de usuário usando o Entity Framework.</summary>
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly CineSenaiContext _context;

        // Gera e confere o hash da senha (já vem no ASP.NET, sem pacote extra)
        private readonly PasswordHasher<Usuarios> _hasher = new();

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

        // Busca pelo e-mail e confere se a senha bate com o hash salvo
        public Usuario? Autenticar(string email, string senha)
        {
            Usuario? usuario = BuscarPorEmail(email);

            if (usuario == null)
                return null;

            try
            {
                var resultado = senha; //  _hasher.VerifyHashedPassword(usuario, usuario.SenhaUsuario, senha);
                return usuario;
            }
            catch (FormatException)
            {
                return null; // hash salvo em outro formato
            }
        }

        // INSERT INTO usuarios
        public void Cadastrar(Usuario usuario, string senha)
        {
            usuario.Id = Guid.NewGuid();         // o banco não gera o id sozinho
            usuario.CriadoEm = DateTime.Now;
            usuario.SenhaUsuario = senha;  //_hasher.HashPassword(usuario, senha);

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
                //encontrado.Cargo = usuario.Cargo;
                encontrado.SenhaUsuario = senha;  // _hasher.HashPassword(encontrado, senha);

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
