using System.ComponentModel.DataAnnotations;

namespace WebApi.Cloths.Dtos
{
    public class LoginResultDto
    {

        public int Id { get; set; }


        [Display(Name = "نقش")]
        [Required(ErrorMessage = "نقش را وارد کنید")]
        public string Role { get; set; }


        [Display(Name = "jwt")]
        public string jwtsetting { get; set; }


        [Display(Name = "موبایل")]
        [Required(ErrorMessage = "موبایل را وارد کنید")]
        public string Mob { get; set; }

        [Display(Name = "رمز عبور")]
        [Required(ErrorMessage = "پسورد را وارد کنید")]
        public string Password { get; set; }

    }
}
