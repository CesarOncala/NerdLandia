using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Models;
using Newtonsoft.Json;

namespace Repositorys
{
    internal class TMDBRepository : ITMDBService
    {
        static HttpClient _TMDb = ApiHttpClient.Create("https://api.themoviedb.org/3/");
        static string key = "api_key=" + Environment.GetEnvironmentVariable("TMDB_API_KEY");

        private readonly IListaUsuarioService _listaUsuarioService;
        private readonly IGenerosService _generosService;
        public TMDBRepository(IListaUsuarioService listaUsuarioService, IGenerosService generos)
        {
            _listaUsuarioService = listaUsuarioService;
            _generosService = generos;
        }
        
          public async Task<List<TMDbData>> EmAlta()
        {

            try
            {
                var content = await _TMDb.GetAsync($"trending/all/day?{key}&language=pt-BR");
                var contentResult = await content.Content.ReadAsStringAsync();
                var results = JsonConvert.DeserializeObject<TMDb_API_Result>(contentResult);

                return results?.results ?? new List<TMDbData>();
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                // TMDb fora do ar ou lento: a página abre sem a lista de destaques
                return new List<TMDbData>();
            }
        }

        public async Task<TMDb_API_Result> Search(string search)
        {
            try
            {
                var content = await _TMDb.GetAsync($"search/multi?{key}&language=pt-BR&query={Uri.EscapeDataString(search ?? string.Empty)}&include_adult=false");
                var contentResult = await content.Content.ReadAsStringAsync();
                var results = JsonConvert.DeserializeObject<TMDb_API_Result>(contentResult);

                return results ?? new TMDb_API_Result { results = new List<TMDbData>() };
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                // TMDb fora do ar ou lento: a busca mostra só os jogos do IGDB
                return new TMDb_API_Result { results = new List<TMDbData>() };
            }
        }

        public async Task<TMDbFinalDetails> GetItem(int id, string type)
        {

            var content = await _TMDb.GetAsync(@$"{type}/{id}?{key}&language=pt-BR");
            var contentResult = await content.Content.ReadAsStringAsync();

            var results = JsonConvert.DeserializeObject<TMDbDetails>(contentResult);

            var images = JsonConvert.DeserializeObject<Wallpapers>(
                await _TMDb.GetStringAsync(@$"{type}/{id}/images?{key}"));

            var videos = JsonConvert.DeserializeObject<Videos>(
                await _TMDb.GetStringAsync(@$"{type}/{id}/videos?{key}"));

            var data = new TMDbFinalDetails();

            data.Infos = results;
            data.videos = videos;
            data.Wallpapers = images;
            data.Id = id;

            return data;
        }

        public async Task<bool> Save(int id, string type)
        {
            type = type.Split('-')[1];

            if (this._listaUsuarioService.GetByFilter(o => o.itemId == id && !o.IsGame).Any())
                return false;

            var elemnt = await this.GetItem(id, type);


            List<Generos> novosGeneros = new List<Generos>();
            List<Generos> existeNoBanco = (await this._generosService.GetAll()).ToList();

            elemnt.Infos.genres.ForEach(o => {
                if(!existeNoBanco.Exists(g=> g.Genero == o.name) )
                      novosGeneros.Add(new Generos { Genero = o.name });
            });
            await this._generosService.SaveRange(novosGeneros);


            return await _listaUsuarioService.Save(new ListaUsuario
            {
                NomeDoConteudo =  elemnt.Infos.title ?? elemnt.Infos.original_title,
                urlCapa = $"https://image.tmdb.org/t/p/original/{elemnt.Infos.poster_path}",
                Categoria = string.Join(", ", elemnt.Infos.genres?.Select(o => o.name)) ?? "",
                AvaliacaoUsuario = 0,
                Status = Enums.Status.Recente,
                QtdAssistida = 0,
                Review = "",
                UsuarioId = GlobalFunctions.LoggedUserId,
                IsGame = false,
                itemId = id
            });

        }
    }
}