using System.ComponentModel.DataAnnotations;

namespace Atividade4.Validations
{
    public class RAValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if(value is null)
            {
                return new ValidationResult("O RA é obrigatório.");
            }

            string ra = value.ToString().Trim().ToUpper();

            if(ra.Length != 8)
            {
                return new ValidationResult("O RA deve conter exatamente 8 caracteres.");
            }

            if (ra[0].ToString() != "R" && ra[1].ToString() != "A")
            {
             return new ValidationResult("Os dois primeiros caracteres do RA deve ser 'RA'.");
            }
            for(int i = 2; i < ra.Length; i++)
            {
                if(!char.IsDigit(ra[i]))
                {
                    return new ValidationResult("Os últimos 6 caracteres do RA devem ser numéricos.");
                }
            }
            return ValidationResult.Success;
        }
    }
}
