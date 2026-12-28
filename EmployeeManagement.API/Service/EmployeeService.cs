
using AutoMapper;
using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;

namespace EmployeeManagement.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMapper _mapper;

        public EmployeeService(
            IEmployeeRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // INSERT EMPLOYEE
        public async Task<int> AddAsync(EmployeeDTO dto)
        {
            var entity = _mapper.Map<Employee>(dto);

            return await _repository.AddAsync(entity);
        }

        // GET ALL EMPLOYEES
        public async Task<IEnumerable<EmployeeDTO>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();

            return _mapper.Map<IEnumerable<EmployeeDTO>>(items);
        }

        // GET EMPLOYEE BY ID
        public async Task<EmployeeDTO?> GetByIdAsync(int employeeId)
        {
            var item = await _repository.GetByIdAsync(employeeId);

            return item == null
                ? null
                : _mapper.Map<EmployeeDTO>(item);
        }

        // UPDATE EMPLOYEE
        public async Task<bool> UpdateAsync(EmployeeDTO dto)
        {
            var entity = _mapper.Map<Employee>(dto);

            return await _repository.UpdateAsync(entity);
        }

        // DELETE EMPLOYEE
        public async Task<bool> DeleteAsync(int employeeId)
        {
            return await _repository.DeleteAsync(employeeId);
        }

        // GET PAGED EMPLOYEES
        public async Task<PagedResultDto<EmployeeDTO>> GetAllPagedAsync(
            string? code,
            string? name,
            string? email,
            int? departmentId,
            bool? isActive,
            int pageNumber,
            int pageSize)
        {
            var result = await _repository.GetAllPagedAsync(
                code,
                name,
                email,
                departmentId,
                isActive,
                pageNumber,
                pageSize);

            return new PagedResultDto<EmployeeDTO>
            {
                Data = _mapper.Map<IEnumerable<EmployeeDTO>>(result.Data),
                TotalRecords = result.TotalRecords
            };
        }
    }
}
