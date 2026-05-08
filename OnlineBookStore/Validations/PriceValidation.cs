using System.ComponentModel.DataAnnotations;

namespace OnlineBookStore.Validations
{
    public class PriceValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            decimal price = Convert.ToDecimal(value);

            if (price > 0 && price <= 10000)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("Price must be between 1 and 10000");
        }
    }
}