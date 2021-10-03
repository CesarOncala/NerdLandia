

using System.Collections.Generic;
using Models;

namespace Repositorys
{
    public interface IIGDBService 
    {
        List<IGDBModelReady> GetItem(int id);
        List<IGDBVisualization> VisualizationSearch(string search);

    }
}