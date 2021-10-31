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
            var items = new List<ListaUsuario> {

                new ListaUsuario{
                        NomeDoConteudo = "StarWars",
                        Status = Status.Concluido,
                        AvaliacaoUsuario = 4,
                        DateCreate = DateTime.Now,
                        Categoria = "Ação"
                  },
                new ListaUsuario{
                        NomeDoConteudo = "StarWars II",
                        Status = Status.Concluido,
                        AvaliacaoUsuario = 5,
                        DateCreate = DateTime.Now,
                        Categoria = "Ação"
                  },
                new ListaUsuario{
                        NomeDoConteudo = "StarWars III",
                        Status = Status.Concluido,
                        AvaliacaoUsuario = 3,
                        DateCreate = DateTime.Now,
                        Categoria = "Ficção"
                  },
                new ListaUsuario{
                        NomeDoConteudo = "StarWars IV",
                        Status = Status.Concluido,
                        AvaliacaoUsuario = 5,
                        DateCreate = DateTime.Now,
                        Categoria = "Terror, Suspense"
                  },
                new ListaUsuario{
                        NomeDoConteudo = "StarWars V",
                        Status = Status.Concluido,
                        AvaliacaoUsuario = 2,
                        DateCreate = DateTime.Now,
                        Categoria = "Ficção,FF"
                  },
                new ListaUsuario{
                        NomeDoConteudo = "StarWars VI",
                        Status = Status.Concluido,
                        AvaliacaoUsuario = 4,
                        DateCreate = DateTime.Now,
                        Categoria = "Ação, Ficção, FF"
                  },
                new ListaUsuario{
                        NomeDoConteudo = "StarWars VII",
                        Status = Status.Concluido,
                        AvaliacaoUsuario = 1,
                        DateCreate = DateTime.Now,
                        Categoria = "Suspense"
                  },


            };



            // this._listaUsuarioService.GetByFilter(x => x.UsuarioId == GlobalFunctions.LoggedUserId)
            // .ToList();

            int TotaldeAvaliacoes = items.Where(x => x.Status == Enums.Status.Concluido).Count();

            int Total5Estrelas = items.Where(x => x.Status == Enums.Status.Concluido && x.AvaliacaoUsuario == 5).Count();

            var top10MaisBemAvalliados =  JsonSerializer.Serialize(items
                .Where(x => x.Status == Enums.Status.Concluido)
                .OrderByDescending(x => x.AvaliacaoUsuario)
                .ThenByDescending(x => x.DateCreate)
                .Take(10)
                .Select(x => new { x.NomeDoConteudo, x.AvaliacaoUsuario })
                .ToList());

            Random random = new Random();

            var GenerosMaisAcessados =
            (from item in items
             group item by item.Categoria into Categorias
             select new GenerosRelatorio
             {
                 qtd = Categorias.Count(),
                 color = $"rgb({random.Next(312, 550)},{random.Next(312, 550)},{random.Next(312, 550)})",
                 Categoria = Categorias.Key
             }
            ).ToList();

            GenerosMaisAcessados.Where(o => o.Categoria.Contains(","))
            .SelectMany(x => x.Categoria.Split(","))
            .ToList()
            .ForEach(o =>
            {
                if (string.IsNullOrWhiteSpace(o))
                    return;

                var item = GenerosMaisAcessados.FirstOrDefault(x => x.Categoria.Trim().ToLower()
                    == o.Trim().ToLower());

                if (item != null)
                    item.qtd++;
                else
                {
                    GenerosMaisAcessados.Add(new GenerosRelatorio
                    {
                        qtd = 1,
                        color = $"rgb({random.Next(100, 500)},{random.Next(100, 500)},{random.Next(100, 500)})",
                        Categoria = o
                    });
                }
            });

               GenerosMaisAcessados = GenerosMaisAcessados.Where(o => !o.Categoria.Contains(",")).ToList();
               object GenerosFinal = JsonSerializer.Serialize(new 
                {
                    labels =  GenerosMaisAcessados.OrderByDescending(o=> o.Categoria).Select(o=> o.Categoria).ToList(),
                    backgroundColors = GenerosMaisAcessados.OrderByDescending(o=> o.Categoria).Select(o=> o.color).ToList(),
                    data = GenerosMaisAcessados.OrderByDescending(o=> o.Categoria).Select(o=> o.qtd).ToList()
               });
             
            return (TotaldeAvaliacoes, Total5Estrelas, top10MaisBemAvalliados, GenerosFinal);

        }
    }
}