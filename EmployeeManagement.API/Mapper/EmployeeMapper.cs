
using AutoMapper;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;

namespace EmployeeManagement.API.Mapper
{
    public class EmployeeMapper : Profile
    {
        public EmployeeMapper()
        {
            CreateMap<Employee, EmployeeDTO>()
                .ReverseMap();
        }
    }
}
