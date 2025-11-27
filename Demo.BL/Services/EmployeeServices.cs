using AutoMapper;
using Demo.BL.Model;
using Demo.BL.Repositery;
using Demo.DAL.Entity;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Services
{
    public class EmployeeServices : IEmployeeServices
    {
        private readonly IGenaricRepositery<Employee> _employee;
        private readonly IMapper _mapper;

        public EmployeeServices(IGenaricRepositery<Employee> employee,IMapper mapper)
        {
            _employee = employee;
            _mapper = mapper;
        }
        public async Task<IEnumerable<EmployeeDTO>> GetEmployeeAsync()
        {
            var data = await _employee.GetAsync(
               filter: a => a.IsActive == true, page: null, pageSize: 0, noTrack:false,
               includeproperties:new List<Expression<Func<Employee, object>>>
               {
                   a=>a.Department
               });
            var result = _mapper.Map<IEnumerable<EmployeeDTO>>(data);
            return result;
        }
        public async Task<IEnumerable<EmployeeDTO>> SearchtEmployeeAsync(string? searchvalue)
        {
            var data = await _employee.GetAsync(
              filter: a => a.IsActive == true && a.Name.Contains(searchvalue), 
              page: null, pageSize: 0, noTrack: false,
              includeproperties: new List<Expression<Func<Employee, object>>>
              {
                   a=>a.Department
              });
            var result = _mapper.Map<IEnumerable<EmployeeDTO>>(data);
            return result;
        }
        public async Task<EmployeeDTO> GetEmployeeByIdAsync(int id)
        {
            var data = await _employee.GetById(a=>a.IsActive== true && a.Id==id);
            var result= _mapper.Map<EmployeeDTO>(data);
            return result;
        }

        public void CreateEmployee(EmployeeDTO model)
        {
            var result = _mapper.Map<Employee>(model);
            _employee.Create(result);

        }
        public void updateEmployee(EmployeeDTO model)
        {
            var result = _mapper.Map<Employee>(model);
            _employee.Update(result);
        }
        public void DeleteEmployee(EmployeeDTO model)
        {
            var result=_mapper.Map<Employee>(model);
            result.IsActive= false;
           _employee.Delete(result);
        }

     
    }

    public interface IEmployeeServices
    {
        Task<IEnumerable<EmployeeDTO>> GetEmployeeAsync();
        Task<IEnumerable<EmployeeDTO>> SearchtEmployeeAsync(string? search);
        Task<EmployeeDTO> GetEmployeeByIdAsync(int id);
      

        void CreateEmployee(EmployeeDTO model);
        void updateEmployee(EmployeeDTO model);
        void DeleteEmployee(EmployeeDTO model);

    }
}
