using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Cloths.Models
{
    public class register
    {

        [Display(Name = "نقش")]
        [Required(ErrorMessage = "نقش را وارد کنید")]
        public string Role { get; set; }

        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "ایمیل را وارد کنید")]
        public string Email { get; set; }


        //[Display(Name = "jwt")]
        //public string jwtsetting { get; set; }

        [Display(Name = "موبایل")]
        [Required(ErrorMessage = "موبایل را وارد کنید")]
        [MaxLength(11, ErrorMessage = "مقدار {0} نباید بیش تر از {1} کاراکتر باشد")]
        [MinLength(11, ErrorMessage = "مقدار {0} نباید کم تر از {1} کاراکتر باشد")]
        [Phone(ErrorMessage = "شماره همراه معتبر وارد نمایید")]
        public string Mob { get; set; }

        [Display(Name = "رمز عبور")]
        [Required]
        public string Password { get; set; }

        [Display(Name = "ادرس")]
        [Required(ErrorMessage = "ادرس را وارد کنید")]
        public string Address { get; set; }


        [Display(Name = "کدپستی")]
        [Required(ErrorMessage = "کدپستی را وارد کنید")]
        [Phone(ErrorMessage ="کد پستی معتبر وارد کنید")]
        public string Codeposti { get; set; }

        [Display(Name = "پلاک")]
        [Required(ErrorMessage = "پلاک را وارد کنید")]
        [Phone(ErrorMessage = "پلاک معتبر وارد کنید")]
        public string Plak { get; set; }

    }
}
