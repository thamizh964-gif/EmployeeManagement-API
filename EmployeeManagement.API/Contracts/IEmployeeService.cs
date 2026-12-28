using EmployeeManagement.API.DTO;

namespace EmployeeManagement.API.Contracts
{
    public interface IEmployeeService
    {
        Task<int> AddAsync(EmployeeDTO employee);

        Task<IEnumerable<EmployeeDTO>> GetAllAsync();

        Task<EmployeeDTO?> GetByIdAsync(int employeeId);

        Task<bool> UpdateAsync(EmployeeDTO employee);

        Task<bool> DeleteAsync(int employeeId);

        Task<PagedResultDto<EmployeeDTO>> GetAllPagedAsync(

            string? Code,
            string? Name,
            string? Email,
            int? DepartmentId,
            bool? IsActive,
            int pageNumber,
            int pageSize);
    }
}
