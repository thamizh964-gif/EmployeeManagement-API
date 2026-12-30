using EmployeeManagement.API.DTO;

using EmployeeManagement.API.Entities;


namespace EmployeeManagement.API.Interfaces
{
    public interface IDepartmentService
    {
        Task<int> Insert(DepartmentDTO dto);

        Task<int> Update(int id, DepartmentDTO dto);

        Task<int> Delete(int id);

        Task<IEnumerable<DepartmentDTO>> GetAll();

        Task<DepartmentDTO?> GetById(int id);

        Task<PagedResultDto<DepartmentDTO>> GetPaged(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize);
    }
}
