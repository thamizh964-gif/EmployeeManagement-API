using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;

namespace EmployeeManagement.API.Contracts
{
    public interface IDepartmentRepository
    {
        Task<int> AddAsync(Department department);

        Task<IEnumerable<Department>> GetAllAsync();

        Task<Department?> GetByIdAsync(int departmentId);

        Task<bool> UpdateAsync(Department department);

        Task<bool> DeleteAsync(int departmentId);

        Task<PagedResultDto<Department>> GetAllPagedAsync(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize);
    }
}
