using AutoMapper;
using Company.DAL.Models;
using Company.PL.DTOS;

namespace Company.PL.Mapping
{
    public class DepartmentProfile : Profile
    {
        public DepartmentProfile()
        {
            CreateMap<CreateDepartmentDTO, Department>();
            CreateMap<Department, CreateDepartmentDTO>();
        }
    }
}
