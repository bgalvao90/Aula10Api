using System.ComponentModel.DataAnnotations;
using Atividade5.Validations;

namespace Atividade5.Models
{
    public class Produto
    {
        public int Id { get; set; }
        [Required]
        [StringLength (100, ErrorMessage = "O nome do produto não pode exceder 100 caracteres.")]
        public string Descricao { get; set; }
        [Required ]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }
        [Required]
        public int Estoque { get; set; }
        [CodProdValidation]
        public string CodigoProduto { get; set; }
    }
}
