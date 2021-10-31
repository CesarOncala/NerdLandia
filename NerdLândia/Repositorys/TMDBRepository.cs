using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Models;
using Newtonsoft.Json;

namespace Repositorys
{
    internal class TMDBRepository : ITMDBService
    {
        static HttpClient _TMDb = new HttpClient { BaseAddress = new Uri(@"https://api.themoviedb.org/3/") };
        static string key = "api_key=REMOVED_TMDB_API_KEY&language=pt-BR";

        public async Task<TMDb_API_Result> Search(string search)
        {
            var content = await _TMDb.GetAsync($"search/multi?{key}&query={search}&include_adult=false");
            var contentResult = await content.Content.ReadAsStringAsync();
            var results = JsonConvert.DeserializeObject<TMDb_API_Result>(contentResult);

            return results;
        }

        public async Task<List<TMDbData>> EmAlta()
        {

            var content = await _TMDb.GetAsync($"trending/all/day?{key}");
            var contentResult = await content.Content.ReadAsStringAsync();
            var results = JsonConvert.DeserializeObject<TMDb_API_Result>(contentResult);

            return results.results;
        }



    }
}