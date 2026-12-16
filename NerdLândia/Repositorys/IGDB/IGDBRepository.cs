using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Net.Http;
using System.Threading.Tasks;
using DataAccess.Context;
using Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Repositorys.BaseRepository;
using Repositorys;
using System.Linq;

namespace Repositorys
{
    internal class IGDBRepository : IIGDBService
    {
        static HttpClient IGDBClient = ApiHttpClient.Create("https://api.igdb.com/v4/");
        static readonly HttpClient TokenClient = ApiHttpClient.Create("https://id.twitch.tv/");
        static dynamic token;

        private readonly IListaUsuarioService _listadeUsuarioService;
        private readonly IGenerosService _generosService;
        public IGDBRepository(IListaUsuarioService listaUsuario, IGenerosService generos)
        {
            _listadeUsuarioService = listaUsuario;
            _generosService = generos;

            if (token == null)
                UpdateToken();

        }

        public async Task<IGDBModelReady> GetItem(int id)
        {
            UpdateToken();

            var result = await IGDBClient.PostAsync("games",
             new StringContent($@"fields genres.name, name, platforms, summary, cover.url, storyline, artworks, videos.video_id,
             websites, involved_companies, screenshots.url, screenshots.image_id, id ; where id = {id};"));

            var resultContent = await result.Content.ReadAsStringAsync();
            var itemList = JsonConvert.DeserializeObject<List<IGDBModel_API_Result>>(resultContent);

            return PrepareRawData(itemList).First();
        }


        public async Task<List<IGDBVisualization>> VisualizationSearch(string search)
        {
            UpdateToken();

            var result = await IGDBClient.PostAsync("games",
             new StringContent($@"fields name, cover.url, id, summary; search ""{search}"";"));

            var resultContent = await result.Content.ReadAsStringAsync();
            var itemList = JsonConvert.DeserializeObject<List<IGDBVisualization>>(resultContent);
            return itemList;
        }


        List<IGDBModelReady> PrepareRawData(List<IGDBModel_API_Result> itemList)
        {
            return (from game in itemList

                        // let genreIds = game.genres != null ? (string.Join(",", game.genres)) : ""
                        // let videoIds = game.videos != null ? (string.Join(",", game.videos)) : ""
                        // let screenshots = game.screenshots != null ? (string.Join(",", game.screenshots)) : ""
                    let platforms = game.platforms != null ? (string.Join(",", game.platforms)) : ""
                    let artworks = game.artworks != null ? (string.Join(",", game.artworks)) : ""
                    let websites = game.websites != null ? (string.Join(",", game.websites)) : ""

                    select new IGDBModelReady
                    {

                        Id = game.id,

                        Name = game.name,

                        Cover = game.cover?.url,

                        Story = game.storyline,

                        Summary = game.summary,


                        Videos = game.videos,

                        Generos = game.genres,

                        ScreenShots = game.screenshots,

                        // Generos = game.genres != null ?
                        //                JsonConvert.DeserializeObject<List<IGDBModel_API_Result.Genres>>(IGDBClient
                        //               .PostAsync("genres", new StringContent($"fields name; where id = ({genreIds});"))
                        //               .Result.Content.ReadAsStringAsync().Result) : null,

                        // Videos = game.videos != null ?
                        //                JsonConvert.DeserializeObject<List<IGDBModel_API_Result.Videos>>(IGDBClient
                        //               .PostAsync("game_videos", new StringContent($"fields name, video_id; where id = ({videoIds});"))
                        //               .Result.Content.ReadAsStringAsync().Result) : null,

                        // ScreenShots = game.screenshots != null ?
                        //                 JsonConvert.DeserializeObject<List<IGDBModel_API_Result.ScreenShots>>(IGDBClient
                        //                 .PostAsync("screenshots", new StringContent($"fields image_id, url; where id = ({screenshots});"))
                        //                 .Result.Content.ReadAsStringAsync().Result) : null,

                        PlatForms = game.platforms != null ?
                                          JsonConvert.DeserializeObject<List<IGDBModel_API_Result.PlatForms>>(IGDBClient
                                        .PostAsync("platforms", new StringContent($"fields name, url, category; where id = ({platforms});"))
                                        .Result.Content.ReadAsStringAsync().Result) : null,

                        ArtWork = game.artworks != null ?
                                          JsonConvert.DeserializeObject<List<IGDBModel_API_Result.ArtWorks>>(IGDBClient
                                        .PostAsync("artworks", new StringContent($"fields url, image_id; where id = ({artworks});"))
                                        .Result.Content.ReadAsStringAsync().Result) : null,


                        WebSites = game.websites != null ?
                                          JsonConvert.DeserializeObject<List<IGDBModel_API_Result.ArtWorks>>(IGDBClient
                                        .PostAsync("websites", new StringContent($"fields url, category; where id = ({websites});"))
                                        .Result.Content.ReadAsStringAsync().Result) : null,

                    }).ToList();
        }


        static void UpdateToken(bool ForceUpdate = false)
        {

            if (!(token is System.Net.HttpStatusCode.NoContent) && (ForceUpdate || token == null))
                token = null;
            else
                return;


            try
            {
                IGDBClient.DefaultRequestHeaders.Clear();
                token = GetValidationToken().Result;

                if (!(token is System.Net.HttpStatusCode.NoContent))
                {
                    IGDBClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token.access_token}");

                }

            }
            catch (System.Exception)
            {

                throw;
            }

        }

        async static Task<dynamic> GetValidationToken()
        {
            string client_id = Environment.GetEnvironmentVariable("IGDB_CLIENT_ID"), client_secret = Environment.GetEnvironmentVariable("IGDB_CLIENT_SECRET");

            IGDBClient.DefaultRequestHeaders.Remove("Client-ID");
            IGDBClient.DefaultRequestHeaders.Add("Client-ID", client_id); // Define client id header

            string acessKey = $"client_id={client_id}&client_secret={client_secret}&grant_type=client_credentials";

            var tokenAddress = new Uri($"https://id.twitch.tv/oauth2/token?{acessKey}");

            var result = await TokenClient.PostAsync(tokenAddress, null);

            if (result.StatusCode == System.Net.HttpStatusCode.OK)
                return JsonObjectAsAnonymous(await result.Content.ReadAsStringAsync());
            else
                return System.Net.HttpStatusCode.NoContent;
        }

        static dynamic JsonObjectAsAnonymous(string JsonContent)
        {

            dynamic descerialized = JsonConvert.DeserializeObject(JsonContent);

            if (descerialized is JObject)
                return JsonConvert.DeserializeObject<ExpandoObject>(JsonContent,
                    new ExpandoObjectConverter()) as dynamic;
            else
                return descerialized;
        }

        public async Task<bool> Save(int id)
        {
                UpdateToken();
            if (this._listadeUsuarioService.GetByFilter(o => o.itemId == id && o.IsGame).Any())
                return false;


            var elemnt = await this.GetItem(id);

            List<Generos> novosGeneros = new List<Generos>();
            List<Generos> existeNoBanco = (await this._generosService.GetAll()).ToList();

            elemnt.Generos.ForEach(o =>
            {
                if (!existeNoBanco.Exists(g => g.Genero == o.name))
                         novosGeneros.Add(new Generos { Genero = o.name });
            });
            
            if(novosGeneros.Count>0)
                await this._generosService.SaveRange(novosGeneros);

            return await _listadeUsuarioService.Save(new ListaUsuario
            {
                NomeDoConteudo = elemnt.Name,
                urlCapa = elemnt.Cover.Replace("t_thumb", "t_original"),
                Categoria = string.Join(", ", elemnt.Generos?.Select(o => o.name)) ?? "",
                AvaliacaoUsuario = 0,
                Status = Enums.Status.Recente,
                QtdAssistida = 0,
                Review = "",
                UsuarioId = GlobalFunctions.LoggedUserId,
                IsGame = true,
                itemId = id
            });

        }
    }

}
