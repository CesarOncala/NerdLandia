using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using DataAccess.Context;
using Models;
using Repositorys.BaseRepository;

namespace Repositorys
{
    public class UsuarioRepository : Repository<Usuario>, IUsuarioService
    {
        private readonly IAmigosService _amigosService;
        public UsuarioRepository(ApplicationDBContext context, IAmigosService amigos) : base(context)
        {
            this._amigosService = amigos;
        }

        public object Amigos()
        {
            return this._amigosService.GetByFilter(o => o.UsuarioId == GlobalFunctions.LoggedUserId,
              new string[] { "Amigo" }
             ).ToList().Select(o => o.Usuario).Select(o => new object[] {

                       $@"<img src='{(o.Foto.Replace("wwwroot",""))}' class='img-circle elevation-2'
                    style='margin-left: 70px; width: 70px;' alt=' User Image'/>",
                    o.Nome,
                    o.Email,
                    o.Perfil,
                    "<button> Visualizar </button>"
             });
        }

        public async Task<object> Lista()
        {

            var dados = await this.GetAll();

            var dadosFinais = dados.ToList().Select(o => new object[]
            {
               o.Nome,
               o.Perfil.ToString(),
               o.Email,
               string.Format(o.DateCreate.ToString(), CultureInfo.CurrentCulture),
               string.Format(@"
                    <div>
                            <button data-id='{0}' edit class='btn btn-md btn-primary'>Editar</button> 
                            <button data-id='{0}' view class='btn btn-md btn-info'>Visualizar</button> 
                            <button data-id='{0}' delete class='btn btn-md btn-danger'>Deletar</button> 
                   </div>    
          
                ",o.Id)
            });

            return dadosFinais;
        }
    }
}