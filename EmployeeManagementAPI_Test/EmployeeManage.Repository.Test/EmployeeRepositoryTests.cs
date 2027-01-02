
using EmployeeManagement.API.Data;
using EmployeeManagement.API.Entities;
using EmployeeManagement.API.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EmployeeManagementAPI_Test.EmployeeManage.Repository.Test
{
    public class EmployeeRepositoryTests
    {
        private readonly AppDbContext _context;
        private readonly EmployeeRepositories _repository;

        public EmployeeRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(
                    "Server=DESKTOP-RRIC29Q\\MSSQLSERVER2025;Database=DepartmentEmployeeDB_Test;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;"
                )
                .Options;

            _context = new AppDbContext(options);
            _repository = new EmployeeRepositories(_context);
        }

        // GET ALL EMPLOYEES
        [Fact]
        public async Task GetAllAsync_ShouldReturnEmployees()
        {
            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);

            Assert.All(result, employee =>
            {
                Assert.True(employee.Id > 0);
                Assert.False(string.IsNullOrWhiteSpace(employee.Code));
                Assert.False(string.IsNullOrWhiteSpace(employee.Name));
                Assert.False(string.IsNullOrWhiteSpace(employee.Email));
            });
        }

        // GET EMPLOYEE BY ID
        [Fact]
        public async Task GetByIdAsync_ShouldReturnEmployee()
        {
            // Arrange
            var employees = await _repository.GetAllAsync();

            Assert.NotEmpty(employees);

            var expectedId = employees.First().Id;

            // Act
            var result = await _repository.GetByIdAsync(expectedId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedId, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_InvalidId_ShouldReturnNull()
        {
            // Act
            var result = await _repository.GetByIdAsync(-1);

            // Assert
            Assert.Null(result);
        }

        // INSERT EMPLOYEE
        [Fact]
        public async Task AddAsync_ShouldInsertEmployee()
        {
            // Arrange
            var departments = await _context.Department
                .AsNoTracking()
                .ToListAsync();

            Assert.NotEmpty(departments);

            var employee = new Employee
            {
                Code = "E" + Guid.NewGuid().ToString("N").Substring(0, 4),
                Name = "Test Employee",
                Email = $"test{Guid.NewGuid():N}@gmail.com",
                Mobile = "9876543210",
                Salary = 25000,
                JoiningDate = DateTime.Today,
                DepartmentId = departments.First().Id,
                CreatedBy = "UnitTest"
            };

            // Act
            var result = await _repository.AddAsync(employee);

            // Assert
            Assert.True(result > 0);
        }

        // UPDATE EMPLOYEE
        [Fact]
        public async Task UpdateAsync_ShouldUpdateEmployee()
        {
            // Arrange
            var employees = await _repository.GetAllAsync();

            Assert.NotEmpty(employees);

            var employee = employees.First();

            employee.Name = "Updated Test Employee";
            employee.Email = $"updated{Guid.NewGuid():N}@gmail.com";
            employee.UpdatedBy = "UnitTest";

            // Act
            var result = await _repository.UpdateAsync(employee);

            // Assert
            Assert.True(result);
        }

        // DELETE EMPLOYEE
        [Fact]
        public async Task DeleteAsync_ShouldDeleteEmployee()
        {
            // Arrange
            var departments = await _context.Department
                .AsNoTracking()
                .ToListAsync();

            Assert.NotEmpty(departments);

            var employee = new Employee
            {
                Code = "D" + Guid.NewGuid().ToString("N").Substring(0, 4),
                Name = "Delete Test Employee",
                Email = $"delete{Guid.NewGuid():N}@gmail.com",
                Mobile = "9876543210",
                Salary = 20000,
                JoiningDate = DateTime.Today,
                DepartmentId = departments.First().Id,
                CreatedBy = "UnitTest"
            };

            var insertedId = await _repository.AddAsync(employee);

            Assert.True(insertedId > 0);

            // Act
            var result = await _repository.DeleteAsync(insertedId);

            // Assert
            Assert.True(result);

            var deletedEmployee =
                await _repository.GetByIdAsync(insertedId);

            Assert.Null(deletedEmployee);
        }

        // GET PAGED EMPLOYEES
        [Fact]
        public async Task GetAllPagedAsync_ShouldReturnPagedEmployees()
        {
            // Arrange
            int pageNumber = 1;
            int pageSize = 10;

            // Act
            var result = await _repository.GetAllPagedAsync(
                null,
                null,
                null,
                null,
                null,
                pageNumber,
                pageSize);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.True(result.TotalRecords >= 0);
            Assert.True(result.Data.Count() <= pageSize);
        }
    }
}
