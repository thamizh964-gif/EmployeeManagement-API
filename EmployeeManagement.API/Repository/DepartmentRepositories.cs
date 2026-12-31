
using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EmployeeManagement.API.Repositories
{
    public class DepartmentRepositories : IDepartmentRepository
    {
        private readonly AppDbContext _dbContext;

        public DepartmentRepositories(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Insert
        public async Task<int> AddAsync(Department department)
        {
            var connection = _dbContext.Database.GetDbConnection();

            bool shouldClose = connection.State != ConnectionState.Open;

            if (shouldClose)
                await connection.OpenAsync();

            try
            {
                await using var command = connection.CreateCommand();

                command.CommandText = "sp_Department_Insert";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@Code", department.Code));
                command.Parameters.Add(new SqlParameter("@Name", department.Name));
                command.Parameters.Add(new SqlParameter(
                    "@Description", (object?)department.Description ?? DBNull.Value));
                command.Parameters.Add(new SqlParameter("@CreatedBy", department.CreatedBy));

                var result = await command.ExecuteScalarAsync();

                return Convert.ToInt32(result);
            }
            finally
            {
                if (shouldClose)
                    await connection.CloseAsync();
            }
        }

        // Update
        public async Task<bool> UpdateAsync(Department department)
        {
            var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
                @"EXEC sp_Department_Update 
            @Id,
            @Code,
            @Name,
            @Description,
            @IsActive,
            @UpdatedBy",
                new SqlParameter("@Id", department.Id),
                new SqlParameter("@Code", department.Code),
                new SqlParameter("@Name", department.Name),
                new SqlParameter("@Description",
                    (object?)department.Description ?? DBNull.Value),
                new SqlParameter("@IsActive", department.IsActive),
                new SqlParameter("@UpdatedBy",
                    (object?)department.UpdatedBy ?? DBNull.Value)
            );

            return affectedRows > 0;
        }

        // Delete
        public async Task<bool> DeleteAsync(int departmentId)
        {
            var parameter = new SqlParameter("@Id", departmentId);

            var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
                "EXEC sp_Department_Delete @Id",
                parameter);

            return affectedRows > 0;
        }

        // GetAll
        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _dbContext.Department
                .FromSqlRaw("EXEC sp_Department_GetAll")
                .AsNoTracking()
                .ToListAsync();
        }

        // GetById
        public async Task<Department?> GetByIdAsync(int departmentId)
        {
            var parameter = new SqlParameter("@Id", departmentId);

            var departments = await _dbContext.Department
                .FromSqlRaw("EXEC sp_Department_GetById @Id", parameter)
                .AsNoTracking()
                .ToListAsync();

            return departments.FirstOrDefault();
        }

        // GetPaged
        public async Task<PagedResultDto<Department>> GetAllPagedAsync(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber,
            int pageSize)
        {
            var result = new PagedResultDto<Department>();
            var departments = new List<Department>();

            var connection = _dbContext.Database.GetDbConnection();

            bool shouldClose = connection.State != ConnectionState.Open;

            if (shouldClose)
                await connection.OpenAsync();

            try
            {
                await using var command = connection.CreateCommand();

                command.CommandText = "sp_Department_GetPaged";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter(
                    "@Code", (object?)code ?? DBNull.Value));

                command.Parameters.Add(new SqlParameter(
                    "@Name", (object?)name ?? DBNull.Value));

                command.Parameters.Add(new SqlParameter(
                    "@IsActive", (object?)isActive ?? DBNull.Value));

                command.Parameters.Add(new SqlParameter(
                    "@PageNumber", pageNumber));

                command.Parameters.Add(new SqlParameter(
                    "@PageSize", pageSize));

                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var department = new Department
                    {
                        Id = reader.GetInt32(0),
                        Code = reader.GetString(1),
                        Name = reader.GetString(2),
                        Description = reader.IsDBNull(3)
                            ? null : reader.GetString(3),
                        IsActive = reader.GetBoolean(4),
                        CreatedBy = reader.GetString(5),
                        CreatedDate = reader.GetDateTime(6),
                        UpdatedBy = reader.IsDBNull(7)
                            ? null : reader.GetString(7),
                        UpdatedDate = reader.IsDBNull(8)
                            ? null : reader.GetDateTime(8)
                    };

                    result.TotalRecords = reader.GetInt32(9);

                    departments.Add(department);
                }

                result.Data = departments;

                return result;
            }
            finally
            {
                if (shouldClose)
                    await connection.CloseAsync();
            }
        }
    }
}
