using AutoMapper;
using Demo.BL.Model;
using Demo.BL.Repositery;
using Demo.DAL.Entity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Services
{
    public class DistractServices : IDistractServices
    {
        private readonly IGenaricRepositery<Distract> _distract;
        private readonly IMapper _mapper;

        public DistractServices(IGenaricRepositery<Distract> distract,IMapper mapper)
        {
            _distract = distract;
            _mapper = mapper;
        }

        public async Task<IEnumerable> GetDistractsAsync()
        {
            var data = await _distract.GetAsync(a => a.IsActive == true);
            var result = _mapper.Map<IEnumerable<DistractDTO>>(data);
          
            return result;
        }

        public async Task<IEnumerable<DistractDTO>> GetDistractsByCityId(int cityid)
        {
            var data= await _distract.GetAsync(a=>a.IsActive==true && a.CityId==cityid);
            var result=_mapper.Map<IEnumerable<DistractDTO>>(data);

            return result;
        }

    }



    public interface IDistractServices
    {
        Task<IEnumerable> GetDistractsAsync();

        
        Task<IEnumerable<DistractDTO>> GetDistractsByCityId(int cityid);
    }




}
