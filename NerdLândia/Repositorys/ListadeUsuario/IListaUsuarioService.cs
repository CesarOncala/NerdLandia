using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorys
{
    public interface IListaUsuarioService : IRepository<ListaUsuario>
    {
        object Lista(int? FiltrarGenero, string MostrarPor, int Status);
        IEnumerable<ListaUsuario> Favoritos();
    }
}