

using System.Collections.Generic;
using Models;

namespace Repositorys
{
    public interface IIGDBService 
    {
        List<IGDBModelReady> Search(string search, int totalItems);

    }
}