using AutoMapper;
using WebApi.Cloths.Dtos;
using WebApi.Cloths.Entitie;

namespace WebApi.Cloths.Mappings
{
    public class ModelsMapper : Profile
    {
        public ModelsMapper()
        {
            CreateMap<Gcloth, GclothsDto>().ReverseMap();
            CreateMap<Cloth, ClothsDto>().ReverseMap();
            CreateMap<User, LoginResultDto>().ReverseMap();
            CreateMap<Gcloth, GClothSearchDto>().ReverseMap();
        }
    }
}
