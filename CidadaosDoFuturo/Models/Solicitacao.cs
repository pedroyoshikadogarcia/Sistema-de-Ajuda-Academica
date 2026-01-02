using System.ComponentModel.DataAnnotations;

namespace CidadaosDoFuturo.Models
{
    public class Solicitacao
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do aluno é obrigatório")]
        [Display(Name = "Nome do Aluno")]
        public string NomeAluno { get; set; }

        [Required(ErrorMessage = "Escolha uma matéria")]
        public string Materia { get; set; } 

        [Required(ErrorMessage = "Descreva a sua dúvida")]
        [Display(Name = "Dúvida / Assunto")]
        public string Duvida { get; set; }

        [Display(Name = "Contato (WhatsApp/Email)")]
        public string Contato { get; set; }

        public bool Resolvido { get; set; } = false;

        [Display(Name = "Respondido por")]
        public string? NomeRespondente { get; set; } 

        [Display(Name = "Resposta / Explicação")]
        public string? Resposta { get; set; }


    }
}