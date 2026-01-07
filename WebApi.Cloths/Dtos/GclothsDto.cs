using System.ComponentModel.DataAnnotations;

namespace WebApi.Cloths.Dtos
{
    public class GclothsDto
    {
        public int Id { get; set; }
        [Display(Name = "عنوان گروه")]
        [Required(ErrorMessage ="؛عنوان گروه را وارد کنید")]
        [MaxLength(300, ErrorMessage = "طوا حداکثر ۳۰۰ کاراکتر است")]
        public string Title { get; set; }
    }
}
