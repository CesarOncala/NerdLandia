using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using DataAccess.Context;
using Models;
using Repositorys.BaseRepository;

namespace Repositorys
{
    public class UsuarioRepository : Repository<Usuario>,IUsuarioService
    {
           public UsuarioRepository(ApplicationDBContext context) : base(context) { }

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