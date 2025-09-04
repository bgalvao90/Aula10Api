using System.ComponentModel.DataAnnotations;

namespace Atividade5.Validations
{
    public class CodProdValidation : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
            {
                return new ValidationResult("O código do produto é obrigatório.");
            }

            string codProd = value.ToString()!.Trim();

            if (codProd.Length != 8)
            {
                return new ValidationResult("O código do produto deve conter exatamente 8 caracteres.");
            }

            if (!codProd.Substring(0, 3).Equals(codProd.Substring(0, 3).ToUpper()))
            {
                return new ValidationResult("Os três primeiros caracteres do código do produto devem ser letras maiúsculas.");
            }

            if (codProd[3] != '-')
            {
                return new ValidationResult("O quarto caractere do código do produto deve ser um hífen ('-').");
            }

            for (int i = 4; i < codProd.Length; i++)
            {
                if (!char.IsDigit(codProd[i]))
                {
                    return new ValidationResult("Os últimos quatro caracteres do código do produto devem ser numéricos.");
                }
            }
            return ValidationResult.Success;
        }
    }
}
