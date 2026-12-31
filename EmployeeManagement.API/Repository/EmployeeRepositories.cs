using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EmployeeManagement.API.Repositories
{
    public class EmployeeRepositories : IEmployeeRepository
    {
        private readonly AppDbContext _dbContext;

        public EmployeeRepositories(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // INSERT EMPLOYEE
        public async Task<int> AddAsync(Employee employee)
        {
            var connection = _dbContext.Database.GetDbConnection();

            bool shouldClose = connection.State != ConnectionState.Open;

            if (shouldClose)
                await connection.OpenAsync();

            try
            {
                await using var command = connection.CreateCommand();

                command.CommandText = "sp_Employee_Insert";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@Code", employee.Code));
                command.Parameters.Add(new SqlParameter("@Name", employee.Name));
                command.Parameters.Add(new SqlParameter("@Email", employee.Email));
                command.Parameters.Add(new SqlParameter(
                    "@Mobile", (object?)employee.Mobile ?? DBNull.Value));
                command.Parameters.Add(new SqlParameter("@Salary", employee.Salary));
                command.Parameters.Add(new SqlParameter("@JoiningDate", employee.JoiningDate));
                command.Parameters.Add(new SqlParameter("@DepartmentId", employee.DepartmentId));
                command.Parameters.Add(new SqlParameter("@CreatedBy", employee.CreatedBy));

                var result = await command.ExecuteScalarAsync();

                return Convert.ToInt32(result);
            }
            finally
            {
                if (shouldClose)
                    await connection.CloseAsync();
            }
        }

        // UPDATE EMPLOYEE
        public async Task<bool> UpdateAsync(Employee employee)
        {
            var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
                @"EXEC sp_Employee_Update
                    @Id,
                    @Code,
                    @Name,
                    @Email,
                    @Mobile,
                    @Salary,
                    @JoiningDate,
                    @DepartmentId,
                    @IsActive,
                    @UpdatedBy",
                new SqlParameter("@Id", employee.Id),
                new SqlParameter("@Code", employee.Code),
                new SqlParameter("@Name", employee.Name),
                new SqlParameter("@Email", employee.Email),
                new SqlParameter("@Mobile", (object?)employee.Mobile ?? DBNull.Value),
                new SqlParameter("@Salary", employee.Salary),
                new SqlParameter("@JoiningDate", employee.JoiningDate),
                new SqlParameter("@DepartmentId", employee.DepartmentId),
                new SqlParameter("@IsActive", employee.IsActive),
                new SqlParameter("@UpdatedBy", (object?)employee.UpdatedBy ?? DBNull.Value)
            );

            return affectedRows > 0;
        }

        // GET EMPLOYEE BY ID
        public async Task<Employee?> GetByIdAsync(int employeeId)
        {
            var items = await _dbContext.Employee
                .FromSqlRaw(
                    "EXEC sp_Employee_GetById @Id",
                    new SqlParameter("@Id", employeeId))
                .AsNoTracking()
                .ToListAsync();

            return items.FirstOrDefault();
        }

        // GET ALL EMPLOYEES
        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _dbContext.Employee
                .FromSqlRaw("EXEC sp_Employee_GetAll")
                .AsNoTracking()
                .ToListAsync();
        }

        // DELETE EMPLOYEE
        public async Task<bool> DeleteAsync(int employeeId)
        {
            var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
                "EXEC sp_Employee_Delete @Id",
                new SqlParameter("@Id", employeeId));

            return affectedRows > 0;
        }

        // GET PAGED EMPLOYEES
        public async Task<PagedResultDto<Employee>> GetAllPagedAsync(
            string? code,
            string? name,
            string? email,
            int? departmentId,
            bool? isActive,
            int pageNumber,
            int pageSize)
        {
            var connection = _dbContext.Database.GetDbConnection();

            bool closeConnection = connection.State != ConnectionState.Open;

            if (closeConnection)
                await connection.OpenAsync();

            try
            {
                await using var command = connection.CreateCommand();

                command.CommandText = "sp_Employee_GetPaged";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(
                    new SqlParameter("@Code", (object?)code ?? DBNull.Value));

                command.Parameters.Add(
                    new SqlParameter("@Name", (object?)name ?? DBNull.Value));

                command.Parameters.Add(
                    new SqlParameter("@Email", (object?)email ?? DBNull.Value));

                command.Parameters.Add(
                    new SqlParameter("@DepartmentId", (object?)departmentId ?? DBNull.Value));

                command.Parameters.Add(
                    new SqlParameter("@IsActive", (object?)isActive ?? DBNull.Value));

                command.Parameters.Add(
                    new SqlParameter("@PageNumber", pageNumber));

                command.Parameters.Add(
                    new SqlParameter("@PageSize", pageSize));

                await using var reader = await command.ExecuteReaderAsync();

                var employees = new List<Employee>();
                int totalRecords = 0;

                // FIRST RESULT: EMPLOYEE LIST
                while (await reader.ReadAsync())
                {
                    employees.Add(new Employee
                    {
                        Id = reader.GetInt32(0),
                        Code = reader.GetString(1),
                        Name = reader.GetString(2),
                        Email = reader.GetString(3),

                        Mobile = reader.IsDBNull(4)
                            ? null
                            : reader.GetString(4),

                        Salary = reader.GetDecimal(5),
                        JoiningDate = reader.GetDateTime(6),
                        DepartmentId = reader.GetInt32(7),

                        IsActive = reader.GetBoolean(9),

                        CreatedBy = reader.GetString(10),
                        CreatedDate = reader.GetDateTime(11),

                        UpdatedBy = reader.IsDBNull(12)
                            ? null
                            : reader.GetString(12),

                        UpdatedDate = reader.IsDBNull(13)
                            ? null
                            : reader.GetDateTime(13)
                    });
                }

                // SECOND RESULT: TOTAL COUNT
                if (await reader.NextResultAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        totalRecords = reader.GetInt32(0);
                    }
                }

                return new PagedResultDto<Employee>
                {
                    Data = employees,
                    TotalRecords = totalRecords
                };
            }
            finally
            {
                if (closeConnection)
                    await connection.CloseAsync();
            }
        }
    }
}
