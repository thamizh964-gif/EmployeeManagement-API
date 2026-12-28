using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;

namespace EmployeeManagement.API.Contracts
{
    public interface IEmployeeRepository
    {
        Task<int> AddAsync(Employee employee);

        Task<IEnumerable<Employee>> GetAllAsync();

        Task<Employee?> GetByIdAsync(int employeeId);

        Task<bool> UpdateAsync(Employee employee);

        Task<bool> DeleteAsync(int employeeId);

        Task<PagedResultDto<Employee>> GetAllPagedAsync(

            string? Code,
            string? Name,
            string? Email,
            int? DepartmentId,
            bool? IsActive,
            int pageNumber,
            int pageSize);

    }
}
