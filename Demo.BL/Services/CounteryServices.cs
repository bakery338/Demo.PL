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
    public class CounteryServices : ICounteryServices
    {
        private readonly IMapper _mapper;
        private readonly IGenaricRepositery<Countery> _countery;

        public CounteryServices( IGenaricRepositery<Countery> countery, IMapper mapper)
        {
            _mapper = mapper;
            _countery = countery;
        }
        public async Task<IEnumerable<CounteryDTO>> GetCounteriesAsyn()
        {
            var data= await _countery.GetAsync(filter:a=>a.IsActive==true );
            var result=  _mapper.Map<IEnumerable<CounteryDTO>>(data);

            return result;
        }
    }

    public interface ICounteryServices
    {
        Task<IEnumerable<CounteryDTO>> GetCounteriesAsyn();
    }

}
