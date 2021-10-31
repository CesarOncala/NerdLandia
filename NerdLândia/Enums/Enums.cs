using System.ComponentModel.DataAnnotations;

namespace Enums
{

   public enum incidente
    {
        Sugestao = 1,
        Suporte = 2,
        Avaliar = 3
    };

    public enum Status
    {
        Todos = 0,

       Jogando = 1,
       Assistindo = 2, 
       [Display(Name = "Adicionado Recentemente")]
       Recente = 3,
       Concluido = 4,
       Dropado = 5,
       [Display(Name = "Tá na Lista !")]
       NaLista = 6
    }

}