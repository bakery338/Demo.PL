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
    public class CityServices: ICityServices
    {
        private readonly IGenaricRepositery<City> city;
        private readonly IMapper mapper;

        public CityServices(IGenaricRepositery<City> _city, IMapper _mapper)
        {
            city = _city;
            mapper = _mapper;
        }

        public async Task<IEnumerable<CityDTO>> GetCityByCounteryId(int counteryid)
        {
            var data= await city.GetAsync(a=>a.IsActive==true && a.CounteryId==counteryid);
            var result=  mapper.Map<IEnumerable<CityDTO>>(data);
            return result;
        }
    }

    public interface ICityServices
    {
        Task<IEnumerable<CityDTO>> GetCityByCounteryId(int counteryid);
    }
}
