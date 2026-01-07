namespace WebApp.Cloths.Models
{
    public class GroupPaging
    {
        public int DataCount { get; set; }
        public int PageId { get; set; }
        public int PageCount { get; set; }
        public int Take { get; set; }
        public int StartPage { get; set; }
        public int EndPage { get; set; }

        public List<GClothSearchModel> gCloths { get; set; }
        public string Filter { get; set; }
    }
}
