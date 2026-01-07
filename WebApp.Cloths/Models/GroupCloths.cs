using System.ComponentModel.DataAnnotations;

namespace WebApp.Cloths.Models
{
    public class GroupCloths
    {
        public int Id { get; set; }
        [Display(Name = "عنوان گروه")]
        [Required(ErrorMessage = "؛عنوان گروه را وارد کنید")]
        [MaxLength(300, ErrorMessage = "طوا حداکثر ۳۰۰ کاراکتر است")]
        public string Title { get; set; }
    }
}
