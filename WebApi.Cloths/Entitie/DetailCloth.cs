using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Cloths.Entitie
{
    public class DetailCloth
    {
        [Key]
        public int Id { get; set; }

        public int Id_cloth { get; set; }

        [Display(Name = "نام سایز")]
        [Required]
        public string NameSize { get; set; }

        [Display(Name = "قد لباس")]
        [Required]
        public int Ghad { get; set; }

        [Display(Name = "تعداد کل")]
        [Required]
        public int GHadA { get; set; }

        [Required]
        [Display(Name = "دور سینه")]
        public int Dorsine { get; set; }

        [Required]
        [Display(Name = "دور کمر")]
        public int Dorekamar { get; set; }

        [Required]
        [Display(Name = "سرشانه")]
        [MaxLength(300)]
        public int Sarshaneh { get; set; }



        [Display(Name = "دور مچ")]
        [Required]
        public int Dormoch { get; set; }



        [Display(Name = "دور بازو")]
        [Required]
        public int Dorbazo { get; set; }



        [Display(Name = "رنگ")]
        [Required]
        public string Color { get; set; }



        [Display(Name = "تعداد")]
        [Required]
        public int Number { get; set; }

        //[ForeignKey("Id_cloth")]
        //public virtual Cloth Cloths { get; set; }
    }
}
