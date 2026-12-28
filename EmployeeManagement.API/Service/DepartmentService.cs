
using AutoMapper;
using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;
using EmployeeManagement.API.Interfaces;
using EntitiesEmployeeManagement.API.Entities;

namespace EmployeeManagement.API.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repository;
        private readonly IMapper _mapper;

        public DepartmentService(
            IDepartmentRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // Insert
        public async Task<int> Insert(DepartmentDTO departmentDTO)
        {
            var department = _mapper.Map<Department>(departmentDTO);

            return await _repository.Insert(department);
        }

        // Update
        public async Task<int> Update(
            int id,
            DepartmentDTO departmentDTO)
        {
            var department = _mapper.Map<Department>(departmentDTO);

            var result = await _repository.Update(id, department);

            return result;
        }

        // Delete
        public async Task<int> Delete(int id)
        {
            var result = await _repository.Delete(id);

            return result;
        }

        // GetAll
        public async Task<IEnumerable<DepartmentDTO>> GetAll()
        {
            var departments = await _repository.GetAll();

            return _mapper.Map<IEnumerable<DepartmentDTO>>(departments);
        }

        // GetById
        public async Task<DepartmentDTO?> GetById(int id)
        {
            var department = await _repository.GetById(id);

            return _mapper.Map<DepartmentDTO?>(department);
        }

        // GetPaged
        public async Task<IEnumerable<DepartmentDTO>> GetPaged(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize)
        {
            var departments = await _repository.GetPaged(
                code,
                name,
                isActive,
                pageNumber,
                pageSize);

            return _mapper.Map<IEnumerable<DepartmentDTO>>(departments);
        }
    }
}
