using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace PhotoCatalogMini.Web.Validation
{
    public class StartWithUppercaseAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string text || string.IsNullOrEmpty(text))
            {
                return ValidationResult.Success;
            }

            var first = text.Trim()[0];
            if (!char.IsLetter(first) || char.IsUpper(first))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(ErrorMessage ?? "Заглавието трябва да започва с главна буква.");
        }
    }
}