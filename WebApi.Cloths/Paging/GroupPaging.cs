using WebApi.Cloths.Dtos;

namespace WebApi.Cloths.Paging
{
    public class GroupPaging:BasePaging
    {
        public List<GClothSearchDto> gCloths {  get; set; }
        public string Filter { get; set; }
    }
}
