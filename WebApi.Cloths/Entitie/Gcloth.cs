using System.ComponentModel.DataAnnotations;

namespace WebApi.Cloths.Entitie
{
    public class Gcloth
    {
        [Key]
        public int Id { get; set; }
        [Display(Name = "عنوان گروه")]
        [Required]
        [MaxLength(300)]
        public string Title { get; set; }



        public virtual ICollection<Cloth> Cloths { get; set; }
    }
}
