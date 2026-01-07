using System.ComponentModel.DataAnnotations;
using WebApi.Cloths.Dtos;

namespace WebApi.Cloths.ModelValidation
{
    public class EmailValidation:ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
           var usernew=(UserNew)validationContext.ObjectInstance;
            if (usernew.Email.EndsWith("@yahoo.com"))
                return ValidationResult.Success;
            else
                return new ValidationResult("ایمیل باید یاهو باشد");
        }
    }
}
