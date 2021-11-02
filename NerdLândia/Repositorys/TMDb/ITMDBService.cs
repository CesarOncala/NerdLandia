using System.Collections.Generic;
using System.Threading.Tasks;
using Models;

namespace Repositorys
{
    public interface ITMDBService
    {
       Task<TMDb_API_Result> Search(string search);
        Task<TMDbFinalDetails> GetItem(int id, string type);
        Task<bool> Save(int id, string type);
       Task<List<TMDbData>> EmAlta();
    }
}