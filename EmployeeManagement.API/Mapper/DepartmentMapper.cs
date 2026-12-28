
using AutoMapper;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;
using EntitiesEmployeeManagement.API.Entities;

namespace EmployeeManagement.API.Mapper
{
    public class DepartmentMapper : Profile
    {
        public DepartmentMapper()
        {
            CreateMap<Department, DepartmentDTO>()
                .ReverseMap();
        }
    }
}
