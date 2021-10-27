using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorys
{
    public interface IListaUsuarioService : IRepository<ListaUsuario>
    {
        public object Lista(string FiltrarGenero, string MostrarPor, int Status);
    }
}