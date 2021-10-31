using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorys
{
    public interface IListaUsuarioService : IRepository<ListaUsuario>
    {
        int UserId { get; set; }
        object Lista(string FiltrarGenero, string MostrarPor, int Status);
    }
}