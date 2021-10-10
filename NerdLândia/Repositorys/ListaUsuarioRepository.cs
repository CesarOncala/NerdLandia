using DataAccess.Context;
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

        public object Lista()
        {
            var dadosFiltrados = this.GetByFilter(o => o.Id > 0).ToList();

            var dadosFinais = dadosFiltrados.Select(o => new object[]
            {
                $"<img heigth='150' width='150' src='{(o.urlCapa ?? "#")}' />",
                o.NomeDoConteudo,
                o.Categoria.ToString(),
                $@"          <span preenchido='{o.AvaliacaoUsuario}' class='fa fa-star'></span>
                            <span class='fa fa-star'></span>
                            <span class='fa fa-star'></span>
                            <span class='fa fa-star'></span>
                            <span class='fa fa-star'></span>",
                o.Status.ToString(),
                !o.IsGame? $"{o.QtdAssistida}/{938}" : $"{o.QtdAssistida}",
                $"<p>{o.Review}</p>",
               string.Format(@"
                    <div>
                            <button data-id='{0}' edit class='btn btn-lg btn-primary'>Editar</button> 
                            <button data-id='{0}' view class='btn btn-lg btn-info'>Visualizar</button>
                            <button data-id='{0}' delete class='btn btn-lg btn-danger'>Deletar</button> 
                   </div>    
          
                ",o.Id)
            });

            return dadosFinais;

        }

    }
}
