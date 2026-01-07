using System.ComponentModel.DataAnnotations;

namespace WebApp.Cloths.Models
{
    public class LoginModel
    {
        [Display(Name = "موبایل")]
        [Required(ErrorMessage = "موبایل را وارد کنید")]
        [MaxLength(11, ErrorMessage = "مقدار {0} نباید بیش تر از {1} کاراکتر باشد")]
        [MinLength(11, ErrorMessage = "مقدار {0} نباید کم تر از {1} کاراکتر باشد")]
        [Phone(ErrorMessage = "شماره همراه معتبر وارد نمایید")]
        public string Mob { get; set; }

        [Display(Name = "رمز عبور")]
        [Required]
        public string Password { get; set; }
    }
}
