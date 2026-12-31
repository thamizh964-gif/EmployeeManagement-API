
using AutoMapper;
using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;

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

        // ADD DEPARTMENT
        public async Task<int> AddAsync(DepartmentDTO dto)
        {
            var entity = _mapper.Map<Department>(dto);

            return await _repository.AddAsync(entity);
        }

        // GET ALL DEPARTMENTS
        public async Task<IEnumerable<DepartmentDTO>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();

            return _mapper.Map<IEnumerable<DepartmentDTO>>(items);
        }

        // GET DEPARTMENT BY ID
        public async Task<DepartmentDTO?> GetByIdAsync(int departmentId)
        {
            var item = await _repository.GetByIdAsync(departmentId);

            return item == null
                ? null
                : _mapper.Map<DepartmentDTO>(item);
        }

        // UPDATE DEPARTMENT
        public async Task<bool> UpdateAsync(DepartmentDTO dto)
        {
            var entity = _mapper.Map<Department>(dto);

            return await _repository.UpdateAsync(entity);
        }

        // DELETE DEPARTMENT
        public async Task<bool> DeleteAsync(int departmentId)
        {
            return await _repository.DeleteAsync(departmentId);
        }

        // GET PAGED DEPARTMENTS
        public async Task<PagedResultDto<DepartmentDTO>> GetAllPagedAsync(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize)
        {
            var result = await _repository.GetAllPagedAsync(
                code,
                name,
                isActive,
                pageNumber,
                pageSize);

            return new PagedResultDto<DepartmentDTO>
            {
                Data = _mapper.Map<IEnumerable<DepartmentDTO>>(result.Data),
                TotalRecords = result.TotalRecords
            };
        }
    }
}
