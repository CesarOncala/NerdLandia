using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorys
{
    public interface IListaUsuarioService : IRepository<ListaUsuario>
    {
        public object Lista(int? FiltrarGenero, string MostrarPor, int Status);
    }
}