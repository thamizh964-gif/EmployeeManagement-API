
using EntitiesEmployeeManagement.API.Entities;
using EmployeeManagement.API.DTO;

namespace EmployeeManagement.API.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<int> Insert(Department department);

        Task<int> Update(int id, Department department);

        Task<int> Delete(int id);

        Task<IEnumerable<Department>> GetAll();

        Task<Department?> GetById(int id);

        Task<PagedResultDto<Department>> GetPaged(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize);
    }
}
