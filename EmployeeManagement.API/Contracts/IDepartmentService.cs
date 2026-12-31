using EmployeeManagement.API.DTO;

namespace EmployeeManagement.API.Contracts
{
    public interface IDepartmentService
    {
        Task<int> AddAsync(DepartmentDTO department);

        Task<IEnumerable<DepartmentDTO>> GetAllAsync();

        Task<DepartmentDTO?> GetByIdAsync(int departmentId);

        Task<bool> UpdateAsync(DepartmentDTO department);

        Task<bool> DeleteAsync(int departmentId);

        Task<PagedResultDto<DepartmentDTO>> GetAllPagedAsync(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize);
    }
}
