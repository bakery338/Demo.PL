using AutoMapper;
using Demo.BL.Model;
using Demo.DAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Mapper
{
    public class DomainProfile:Profile
    {
        public DomainProfile()
        {
             CreateMap<DepartmentDTO,Department>().ReverseMap();
            // CreateMap<EmployeeDTO, Employee>().ReverseMap();

            CreateMap<EmployeeDTO, Employee>().ReverseMap()
            .ForPath(des => des.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForPath(des => des.DepartmentCode, opt => opt.MapFrom(src => src.Department.Code));

            CreateMap<CounteryDTO, Countery>().ReverseMap();
            CreateMap<CityDTO, City>().ReverseMap();
            CreateMap<DistractDTO, Distract>().ReverseMap();
            CreateMap<produectDTO, Produect>().ReverseMap();


        }
    }
}
