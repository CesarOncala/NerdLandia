using System.Collections.Generic;
using System.Threading.Tasks;
using Models;

namespace Repositorys
{
    public interface ITMDBService
    {
       Task<TMDb_API_Result> Search(string search);
       Task<List<TMDbData>> EmAlta();
    }
}