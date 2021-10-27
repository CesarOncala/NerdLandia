using Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class ListaUsuario : BaseModel
    {
        [Display( Name = "Nome do Conteudo")]
        public string NomeDoConteudo { get; set; }
        public string urlCapa { get; set; }
        public string Categoria { get; set; }
        public int AvaliacaoUsuario { get; set; }
        public Status Status { get; set; }
        public int QtdAssistida { get; set; }
        public string Review { get; set; }
        public int UsuarioId { get; set; }
        public bool IsGame { get; set; }
        public int itemId { get; set; }
        // public virtual Usuario Usuario { get; set; }

    }
}
