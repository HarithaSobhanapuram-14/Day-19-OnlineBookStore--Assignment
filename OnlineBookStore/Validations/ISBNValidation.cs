using System.ComponentModel.DataAnnotations;

namespace OnlineBookStore.Validations
{
    public class ISBNValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string isbn = value as string;

            if (string.IsNullOrEmpty(isbn))
            {
                return new ValidationResult("ISBN is required");
            }

            if (isbn.Length == 10 || isbn.Length == 13)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("ISBN must be 10 or 13 digits");
        }
    }
}