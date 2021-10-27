using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    [Table("Usuarios")]
    public class Usuario : BaseModel
    {
        [Required(ErrorMessage = "Nome Obrigatório!" )]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Email Obrigatório!" )]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Senha Obrigatória!" )]
        [DataType(DataType.Password)]
        public string Senha { get; set; }

        [Required(ErrorMessage = "Perfil Obrigatório!" )]
        public string Perfil { get; set; }
    }

    public enum Perfil
    {
        Administrador,
        Usuário
    }
}