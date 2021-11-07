using System;
using System.Collections.Generic;
using System.Linq;
using DataAccess.Context;
using Models;
using Repositorys.BaseRepository;
using Enums;
using System.Text.Json;

namespace Repositorys
{
    internal class RelatorioRepository : Repository<ListaUsuario>, IRelatorioService
    {

        private readonly IListaUsuarioService _listaUsuarioService;

        public RelatorioRepository(ApplicationDBContext context, IListaUsuarioService listausuario)
         : base(context)
        {

            _listaUsuarioService = listausuario;
        }

        class GenerosRelatorio
        {
            public int qtd { get; set; }
            public string color { get; set; }
            public string Categoria { get; set; }
        }

        public (int TotaldeAvaliacoes,
        int Total5Estrelas,
        object top10MaisBemAvalliados,
         object CategoriasMaisNotaveis) ItemsRelatorio()
        {

            var items = this._listaUsuarioService.GetByFilter(x => x.UsuarioId == GlobalFunctions.LoggedUserId)
                  .ToList();

            int TotaldeAvaliacoes = items.Where(x => x.Status == Enums.Status.Concluido).Count();

            int Total5Estrelas = items.Where(x => x.Status == Enums.Status.Concluido && x.AvaliacaoUsuario == 5).Count();

            var top10MaisBemAvalliados = JsonSerializer.Serialize(items
                .Where(x => x.Status == Enums.Status.Concluido)
                .OrderByDescending(x => x.AvaliacaoUsuario)
                .ThenByDescending(x => x.DateCreate)
                .Take(10)
                .Select(x => new { x.NomeDoConteudo, x.AvaliacaoUsuario })
                .ToList());

            Random random = new Random();

            // ----------------------------------------------------------------------------

            var GenerosMaisAcessados = (from item in items
                                                    .SelectMany(x => x.Categoria.Split(","))
                                                    .Select(o => o.Trim())
                                                    .OrderByDescending(o => o)
                                                    .ToList()
                                        group item by item into Categorias
                                        select new GenerosRelatorio
                                        {
                                            qtd = Categorias.Count(),
                                            Categoria = Categorias.Key,
                                            color = $"rgb({random.Next(0, 250)},{random.Next(0, 250)},{random.Next(0, 250)})",
                                        }
             ).ToList();


            object GenerosFinal =
            JsonSerializer.Serialize(new
            {
                labels = GenerosMaisAcessados.OrderByDescending(o => o.Categoria).Select(o => o.Categoria).ToList(),
                backgroundColors = GenerosMaisAcessados.OrderByDescending(o => o.Categoria).Select(o => o.color).ToList(),
                data = GenerosMaisAcessados.OrderByDescending(o => o.Categoria).Select(o => o.qtd).ToList()
            });

            return (TotaldeAvaliacoes, Total5Estrelas, top10MaisBemAvalliados, GenerosFinal);

        }
    }
}