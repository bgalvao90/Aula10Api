using System.ComponentModel.DataAnnotations;
using Atividade4.Validations;

namespace Atividade3.Models
{
    public class Aluno
    {
        [RAValidation]
        public string RA { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome não pode exceder 100 caracteres.")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "O email não é válido.")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [CpfValidation]
        public string CPF { get; set; }
        public bool Ativo { get; set; }

    }
}
