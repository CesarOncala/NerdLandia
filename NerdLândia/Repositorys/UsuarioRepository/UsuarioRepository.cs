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
            return this._amigosService.GetByFilter(o => o.UsuarioId == GlobalFunctions.LoggedUserId, new string [] { "Usuario" }
             )
             .Select(o => o.Usuario)
             .Select(o => new object[] {
                       $@"<img src='{FotoUrl(o.Foto)}' class='img-circle elevation-2'
                    style='width: 110px; height:110px' alt=' User Image'/>",
                    o.Nome,
                    o.Email,
                    $@"<button addAmigo='{o.Id}' class='btn btn-info' view> Visualizar </button>
                       <button addAmigo='{o.Id}' class='btn btn-danger' delete> Excluir Amigo </button>
                    "
             });
        }

        // Usuarios sem foto usam o avatar padrao
        private static string FotoUrl(string foto) =>
            string.IsNullOrWhiteSpace(foto) ? "/adminlte3/dist/img/avatar.png" : foto.Replace("wwwroot", "");

        public async Task<object> TodosUsuarios(){
            return (await this.GetAll()).ToList()
             .Where(o=> o.Id != GlobalFunctions.LoggedUserId)
             .Select(o => new object[] {
                       $@"<img src='{FotoUrl(o.Foto)}' class='img-circle elevation-2'
                    style='width: 110px; height:110px' alt=' User Image'/>",
                    o.Nome,
                    o.Email,
                    $"<button addAmigo='{o.Id}'> Adicionar Amigo </button>"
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