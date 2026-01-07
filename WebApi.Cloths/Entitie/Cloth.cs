using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Cloths.Entitie
{
    public class Cloth
    {
        [Key]
        public int id { get; set; }

        public int id_group { get; set; }

        [Display(Name = "عنوان")]
        [Required]
        public string Name { get; set; }

        [Display(Name = "کد لباس")]
        [Required]
        public string Code { get; set; }

        [Display(Name = "تعداد کل")]
        [Required]
        public string Number { get; set; }

        [Required]
        [Display(Name = "قیمت کل")]
        public int price { get; set; }

        [Required]
        [Display(Name = "قیمت واحد")]
        public int Pricetak { get; set; }

        [Required]
        [Display(Name = "جنسیت")]
        [MaxLength(300)]
        public string jen { get; set; }


        [Required]
        [Display(Name = "توضیحات")]
        [MaxLength(300)]
        public string Tozih { get; set; }



        [Display(Name = "درصد تخفیف")]
        [Required]
        public int darsathafif { get; set; }

        [ForeignKey("id_group")]
        public virtual Gcloth Gcloths { get; set; }
        //public virtual ICollection<DetailCloth>? DetailCloths { get; set; }
    }
}
