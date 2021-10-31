

using System.Collections.Generic;
using System.Threading.Tasks;
using Models;

namespace Repositorys
{
    public interface IIGDBService 
    {
        Task<IGDBModelReady> GetItem(int id);
        Task<List<IGDBVisualization>> VisualizationSearch(string search);
        Task<bool> Save(int id);
    }
}