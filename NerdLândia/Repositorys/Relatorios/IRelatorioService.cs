using Models;

namespace Repositorys
{
    public interface IRelatorioService : IRepository<ListaUsuario>
    {
       (int TotaldeAvaliacoes, 
        int Total5Estrelas,
        object top10MaisBemAvalliados,
         object CategoriasMaisNotaveis) ItemsRelatorio();

    }
}