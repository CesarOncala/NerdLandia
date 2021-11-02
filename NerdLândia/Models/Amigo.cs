using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class Amigo : BaseModel
    {


        public int UsuarioId { get; set; }
        public int AmigoId { get; set; }

        [ForeignKey("AmigoId")]
        public virtual Usuario Usuario { get; set; }


    }
}