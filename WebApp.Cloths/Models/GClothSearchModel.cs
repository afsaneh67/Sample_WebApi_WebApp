namespace WebApp.Cloths.Models
{
    public class GClothSearchModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<ClothsModel> Cloths { get; set; }
    }
}
