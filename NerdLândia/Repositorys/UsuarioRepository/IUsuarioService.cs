using System.Threading.Tasks;
using Models;

namespace Repositorys
{
    public interface IUsuarioService : IRepository<Usuario>
    {
        Task<object> Lista();
        object Amigos();
        Task<object> TodosUsuarios();
    }
}