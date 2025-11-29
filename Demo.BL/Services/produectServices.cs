using AutoMapper;
using Demo.BL.Model;
using Demo.BL.Repositery;
using Demo.DAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Services
{
    public class produectServices : IproduectServices
    {
        private readonly IGenaricRepositery<Produect> produect;
        private readonly IMapper mapper;

        public produectServices(IGenaricRepositery<Produect> _produect,IMapper _mapper)
        {
            produect = _produect;
            mapper = _mapper;
        }

        public async Task<IEnumerable<produectDTO>> GetproduecAsync()
        {
            var data= await produect.GetAsync(a=>a.IsActive==true);
            var mapped = mapper.Map<IEnumerable<produectDTO>>(data);
            return mapped;
        }

        public async Task<produectDTO> GetproduectByIdAsync(int id)
        {
            var data= await produect.GetById(a => a.IsActive == true && a.Id == id);
            var mapped = mapper.Map<produectDTO>(data); 
            return mapped;

        }
        public void Createproduec(produectDTO model)
        {
            var result = mapper.Map<Produect>(model);
            produect.Create(result);
        }

        public void Deleteproduec(produectDTO model)
        {
            var result = mapper.Map<Produect>(model);
            produect.Delete(result);
        }

        public void updateproduect(produectDTO model)
        {
            var result = mapper.Map<Produect>(model);
            produect.Update(result);
        }
    }

    public interface IproduectServices
    {
        Task<IEnumerable<produectDTO>> GetproduecAsync();
        Task<produectDTO> GetproduectByIdAsync(int id);


        void Createproduec(produectDTO model);
        void updateproduect(produectDTO model);
        void Deleteproduec(produectDTO model);
    }
}
