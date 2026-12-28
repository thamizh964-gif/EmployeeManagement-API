
using Dapper;
using EmployeeManagement.API.Entities;
using EmployeeManagement.API.Interfaces;
using EntitiesEmployeeManagement.API.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagement.API.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly IConfiguration _configuration;

        public DepartmentRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection Connection =>
            new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

        // Insert
        public async Task<int> Insert(Department department)
        {
            using var db = Connection;

            return await db.ExecuteScalarAsync<int>(
                "sp_Department_insert",
                new
                {
                    department.Code,
                    department.Name,
                    department.Description,
                    department.CreatedBy
                },
                commandType: CommandType.StoredProcedure);
        }

        // Update
        public async Task<int> Update(int id, Department department)
        {
            using var db = Connection;

            return await db.ExecuteAsync(
                "sp_Department_Update",
                new
                {
                    Id = id,
                    department.Code,
                    department.Name,
                    department.Description,
                    department.IsActive,
                    department.UpdatedBy
                },
                commandType: CommandType.StoredProcedure);
        }

        // Delete
        public async Task<int> Delete(int id)
        {
            using var db = Connection;

            return await db.ExecuteAsync(
                "sp_Department_Delete",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }

        // GetAll
        public async Task<IEnumerable<Department>> GetAll()
        {
            using var db = Connection;

            return await db.QueryAsync<Department>(
                "sp_Department_GetAll",
                commandType: CommandType.StoredProcedure);
        }

        // GetById
        public async Task<Department?> GetById(int id)
        {
            using var db = Connection;

            return await db.QueryFirstOrDefaultAsync<Department>(
                "sp_Department_GetById",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
        }

        // GetPaged
        public async Task<IEnumerable<Department>> GetPaged(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize)
        {
            using var db = Connection;

            return await db.QueryAsync<Department>(
                "sp_Department_GetPaged",
                new
                {
                    Code = code,
                    Name = name,
                    IsActive = isActive,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                },
                commandType: CommandType.StoredProcedure);
        }
    }
}
