using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;
using WebApi.Cloths.Context;
using WebApi.Cloths.Dtos;
using WebApi.Cloths.Entitie;
using WebApi.Cloths.Interface.Gcloths;
using WebApi.Cloths.Paging;

namespace WebApi.Cloths.Services.Gcloths
{
    public class GclothServices : IGcloths
    {
        private readonly Dbasecontext _context;
        private readonly IMapper _mapper;
        public GclothServices(Dbasecontext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public bool AddGroupCloths(GclothsDto model)
        {
            _context.Gcloths.Add(_mapper.Map<Gcloth>(model));
            _context.SaveChanges();
            return true;
        }

        public async Task<List<Gcloth>> GetAll()
        {
            List<Gcloth> model =await _context.Gcloths.ToListAsync();
            return model;
        }

        public Gcloth GetById(int id)
        {

            Gcloth model = _context.Gcloths.FirstOrDefault(x => x.Id == id);
            return model;
        }

        public GroupPaging SearchGroupCloths(int pageId, string filter, int take)
        {
            IQueryable<Gcloth> result = _context.Gcloths.Include(x=>x.Cloths);
            if (!string.IsNullOrEmpty(filter))
            { 
                result=result.Where(x=>x.Title.Contains(filter));
            }
            GroupPaging paging1= new GroupPaging();
            paging1.Generate(result,pageId,take);
            paging1.Filter = filter;
            int skip = (pageId - 1) * take;
            paging1.gCloths = new();
            var list=result.Skip(skip).Take(take).ToList();
            list.ForEach(x => { paging1.gCloths.Add(_mapper.Map<GClothSearchDto>(x)); 
            }) ;


            return paging1;
        }

        public bool UpdateGroupCloths(int id, GclothsDto model)
        {
            Gcloth model1 = _context.Gcloths.FirstOrDefault(x => x.Id == id);
            model1.Title = model.Title;

            _context.Gcloths.Update(model1);
            _context.SaveChanges();
            return true;
        }
    }
}
