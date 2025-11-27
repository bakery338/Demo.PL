using AutoMapper;
using Demo.BL.Model;
using Demo.BL.Repositery;
using Demo.DAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Demo.BL.Services
{
    public class DepartmentServices : IDepartmentServices
    {
        private readonly IGenaricRepositery<Department> _department;
        private readonly IMapper _mapper;

        public DepartmentServices(IGenaricRepositery<Department> department,IMapper mapper)
        {
            _department = department;
            _mapper = mapper;
        }

      

        public async Task<IEnumerable<DepartmentDTO>> GetDepartmentAsync()
        {
            var data= await _department.GetAsync(a=>a.IsActive==true);
            var result = _mapper.Map<IEnumerable<DepartmentDTO>>(data);
            ////maping
            //List<DepartmentDTO> result= new List<DepartmentDTO>();
            //foreach (var item in data)
            //{
            //    var model = new DepartmentDTO()
            //     {
            //     Id=item.Id,
            //     Name=item.Name,
            //     IsActive=item.IsActive,
            //     Code=item.Code,
            //     CreatedBy=item.CreatedBy,
            //     CreatedOn=item.CreatedOn
            //     };
            //    result.Add(model);

            //}
            return result;

        }

        public async Task<DepartmentDTO> GetDepartmentByIdAsync(int id)
        {
            var data= await _department.GetById(a=>a.IsActive == true && a.Id==id);
            var result = _mapper.Map<DepartmentDTO>(data);

            //DepartmentDTO result = new DepartmentDTO()
            //{
            //    Id = data.Id,
            //    Name = data.Name,
            //    IsActive = data.IsActive,
            //    Code = data.Code,
            //    CreatedBy = data.CreatedBy,
            //    CreatedOn = data.CreatedOn,
            //    UpdateFlag = data.UpdateFlag
            //};
            return result;

        }
       
        
        public  void CreateDepartment(DepartmentDTO model)
        {
            var result = _mapper.Map<Department>(model);

            //Department d = new Department()
            //{
            //    Id = model.Id,
            //    Name = model.Name,
            //    IsActive = model.IsActive,
            //    Code = model.Code,
            //    CreatedBy = model.CreatedBy,
            //    CreatedOn = model.CreatedOn,
            //    UpdateFlag = model.UpdateFlag
            //};
            _department.Create(result);

        }

        public void DeleteDepartment(DepartmentDTO model)
        {
            var result = _mapper.Map<Department>(model);

            //Department d = new Department()
            //{
            //    Id = model.Id,
            //    Name = model.Name,
            //    IsActive = model.IsActive,
            //    Code = model.Code,
            //    CreatedBy = model.CreatedBy,
            //    CreatedOn = model.CreatedOn,
            //    UpdateFlag = model.UpdateFlag
            //};
            _department.Delete(result);
        }
        public void updateDepartment(DepartmentDTO model)
        {
            var result= _mapper.Map<Department>(model);
            //Department d = new Department()
            //{
            //    Id = model.Id,
            //    Name = model.Name,
            //    IsActive = model.IsActive,
            //    Code = model.Code,
            //    CreatedBy = model.CreatedBy,
            //    CreatedOn = model.CreatedOn,
            //    UpdateFlag = 1
            //};
            _department.Update(result);
        }
    }

    public interface IDepartmentServices
    {
        Task<IEnumerable<DepartmentDTO>> GetDepartmentAsync();
        Task<DepartmentDTO> GetDepartmentByIdAsync(int id);


        void CreateDepartment(DepartmentDTO model);
        void updateDepartment(DepartmentDTO model);
        void DeleteDepartment(DepartmentDTO model);
    }
}
