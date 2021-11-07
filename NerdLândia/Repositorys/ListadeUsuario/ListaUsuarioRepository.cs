using DataAccess.Context;
using Enums;
using Models;
using Repositorys.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositorys
{
    public class ListaUsuarioRepository : Repository<ListaUsuario>, IListaUsuarioService
    {
        public ListaUsuarioRepository(ApplicationDBContext context) : base(context) { }

        public IEnumerable<ListaUsuario> Favoritos()
        {
           return this.GetByFilter(o=>o.Favorito && o.UsuarioId ==   GlobalFunctions.LoggedUserId  );
        }

        public object Lista(string FiltrarGenero = null, string MostrarPor = "", int Status = 0, int? AmigoId = null)
        {

            Func<ListaUsuario, bool> filter = o =>
             {
                 return
                ( ((FiltrarGenero != null && o.Categoria
                 .ToUpper()
                 .Split(',')
                 .Any(t=> FiltrarGenero.ToUpper().Trim().Equals(t.ToUpper().Trim()))
                 ) || FiltrarGenero == "All") &&
                 
                   (MostrarPor == "All" ||
                   (MostrarPor == "Games" && o.IsGame) ||
                   (MostrarPor == "TV" && !o.IsGame))
                   &&
                   (Status == (int)o.Status || Status == 0) &&
                   
                  (AmigoId != null ? (o.UsuarioId == AmigoId) :  (GlobalFunctions.LoggedUserId == o.UsuarioId))
                   
                   );
             };


            var dadosFiltrados = this.GetByFilter(filter).ToList();

            var dadosFinais = dadosFiltrados.Select(o => new object[]
            {
                $"<img heigth='150' width='150' src='{(o.urlCapa ?? "#")}' />",
                o.NomeDoConteudo,
                o.Categoria?.ToString(),
                $@"          <span preenchido='{o.AvaliacaoUsuario}' class='fa fa-star'></span>
                            <span class='fa fa-star'></span>
                            <span class='fa fa-star'></span>
                            <span class='fa fa-star'></span>
                            <span class='fa fa-star'></span>",
                o.Status.ToString(),
                $"{o.QtdAssistida}",
                $"<p>{(o.Review?.Length>55? o.Review.Remove(56) + "..." : o.Review)}</p>",
              

              AmigoId == null ?
               string.Format(@"
                    <div>
                            <button data-id='{0}' edit class='btn btn-md btn-primary'>Editar</button> 
                            <button data-id='{0}' view class='btn btn-md btn-info'>Visualizar</button>
                            <button data-id='{0}' delete class='btn btn-md btn-danger'>Deletar</button> 
                   </div>    
          
                ",o.Id) : $"<div> <button data-id='{o.Id}' view class='btn btn-md btn-info'>Visualizar</button> </div>"
            
            
            });

            return dadosFinais;

        }

    }
}
