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
            var dadosFiltrados = new List<ListaUsuario>(); //this.GetByFilter(o => o.Id > 0).ToList();

            var dadosFinais = dadosFiltrados.Select(o => new object[]
            {
                $"<img heigth='150' width='150' src='{(o.urlCapa ?? "#")}' />",
                o.NomeDoConteudo,
                o.Categoria,
                @"           <span class='fa fa-star checked'></span>
                             <span class='fa fa-star checked'></span>
                            <span class='fa fa-star checked'></span>
                            <span class='fa fa-star'></span>
                            <span class='fa fa-star'></span>",
                //o.AvaliacaoUsuario,
                o.Status,
                $"<input class='form-control' style='width:55%; margin-left:1.3rem' type='number' value='{o.QtdAssistida}' />",
                $"<textarea rows='8' class='form-control'>{o.Review}</textarea>",
                @"
                    <div>
                            <button class='btn btn-md btn-primary'>Editar</button> 
                            <button class='btn btn-md btn-success'>Salvar</button>
                            <button class='btn btn-md btn-danger'>Deletar</button> 
                   </div>    
            
                "
            });

            return dadosFinais;

        }

    }
}
