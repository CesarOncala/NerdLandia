using DataAccess.Context;
using Models;
using Repositorys.BaseRepository;

namespace Repositorys
{
    public class UsuarioRepository : Repository<Usuario>,IUsuarioService
    {
           public UsuarioRepository(ApplicationDBContext context) : base(context) { }
    }
}