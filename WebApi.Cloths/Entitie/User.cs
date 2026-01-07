using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApi.Cloths.Entitie
{
    public class User
    {

        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int Id { get; set; }


        [Display(Name = "نقش")]
        [Required]
        public string Role { get; set; }

        [Display(Name = "ایمیل")]
        [Required]
        public string Email { get; set; }

        [Display(Name = "jwt")]
        public string jwtsetting { get; set; }


        [Display(Name = "موبایل")]
        [Required]
        public string Mob { get; set; }

        [Display(Name = "رمز عبور")]
        [Required]
        public string Password { get; set; }

        [Display(Name = "ادرس")]

        public string Address { get; set; }

        [Display(Name = "کدپستی")]

        public string Codeposti { get; set; }

        [Display(Name = "پلاک")]

        public int Plak { get; set; }

        //public virtual UserDetail UserDetails { get; set; }
    }
}
