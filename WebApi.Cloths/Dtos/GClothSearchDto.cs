namespace WebApi.Cloths.Dtos
{
    public class GClothSearchDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<ClothsDto> Cloths { get; set; }

    }
}
