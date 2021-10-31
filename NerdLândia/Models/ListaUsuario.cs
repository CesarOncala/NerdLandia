using Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class ListaUsuario : BaseModel
    {
        public string NomeDoConteudo { get; set; }
        public string urlCapa { get; set; }
        public genero Categoria { get; set; }
        public int AvaliacaoUsuario { get; set; }
        public Status Status { get; set; }
        public int QtdAssistida { get; set; }
        public string Review { get; set; }
        public int UsuarioId { get; set; }
        public bool IsGame { get; set; }
        public int itemId { get; set; }
        public bool Favorito { get; set; }
        
        
        // public virtual Usuario Usuario { get; set; }

    }
}
