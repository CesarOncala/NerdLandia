using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorys
{
    public interface IListaUsuarioService : IRepository<ListaUsuario>
    {
        object Lista(string FiltrarGenero, string MostrarPor, int Status, int? AmigoId = null);
        IEnumerable<ListaUsuario> Favoritos();
    }
}