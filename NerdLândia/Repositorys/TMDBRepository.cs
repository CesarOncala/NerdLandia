using System;
using System.Net.Http;

namespace Repositorys
{
    internal class TMDBRepository : ITMDBService
    {
        static HttpClient TMDb = new  HttpClient { BaseAddress = new Uri(@"https://api.themoviedb.org/3/{0}
        ?api_key=REMOVED_TMDB_API_KEY&language=pt-BR")};

        

    }
}