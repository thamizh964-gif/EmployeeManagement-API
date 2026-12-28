using EntitiesEmployeeManagement.API.Entities;


namespace EmployeeManagement.API.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<int> Insert(Department department);

        Task<int> Update(int id, Department department);

        Task<int> Delete(int id);

        Task<IEnumerable<Department>> GetAll();

        Task<Department?> GetById(int id);

        Task<IEnumerable<Department>> GetPaged(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize);
    }
}
