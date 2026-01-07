using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Cloths.Entitie
{
    public class UserDetail
    {
        [Key]
        public int Id { get; set; }

        public int Id_user { get; set; }


        [Display(Name = "ادرس")]
        [Required]
        public string Address { get; set; }

        [Display(Name = "کدپستی")]
        [Required]
        public string Codeposti { get; set; }

        [Display(Name = "پلاک")]
        [Required]
        public int Plak { get; set; }
        [ForeignKey("Id_user")]
        public virtual User Users { get; set; }
    }
}
