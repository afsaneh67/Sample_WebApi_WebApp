using System.ComponentModel.DataAnnotations;

namespace WebApp.Cloths.Models
{
    public class ClothsModel
    {
        public int id { get; set; }
        public int id_group { get; set; }
        [Required(ErrorMessage = "عنوان را وارد کنید")]
        public string Name { get; set; }

        [Required(ErrorMessage = "کد را وارد کنید")]
        public string Code { get; set; }

        [Required(ErrorMessage = "تعداد را وارد کنید")]
        public string Number { get; set; }
        [Required(ErrorMessage = "قیمت را وارد کنید")]
        public int price { get; set; }
        [Required(ErrorMessage = "قیمت واحد را وارد کنید")]
        public int Pricetak { get; set; }
        [Required(ErrorMessage = "جنسیت را وارد کنید")]
        public string jen { get; set; }
        [Required(ErrorMessage = "توضیحات را وارد کنید")]
        public string Tozih { get; set; }
        [Required(ErrorMessage = "درصد تخفیف را وارد کنید")]
        public int darsathafif
        {
            get; set;
        }
    }
}
