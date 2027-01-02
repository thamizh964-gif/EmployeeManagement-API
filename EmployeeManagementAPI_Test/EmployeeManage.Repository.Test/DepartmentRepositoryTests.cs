
using EmployeeManagement.API.Data;
using EmployeeManagement.API.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EmployeeManagementAPI_Test.EmployeeManage.Repository.Test
{
    public class DepartmentRepositoryTests
    {
        private readonly AppDbContext _context;
        private readonly DepartmentRepositories _repository;

        public DepartmentRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(
                    "Server=DESKTOP-RRIC29Q\\MSSQLSERVER2025;Database=DepartmentEmployeeDB_Test;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;"
                )
                .Options;

            _context = new AppDbContext(options);
            _repository = new DepartmentRepositories(_context);
        }

        // GET ALL DEPARTMENTS
        [Fact]
        public async Task GetAllAsync_ShouldReturnDepartments()
        {
            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);

            Assert.All(result, department =>
            {
                Assert.True(department.Id > 0);
                Assert.False(string.IsNullOrWhiteSpace(department.Code));
                Assert.False(string.IsNullOrWhiteSpace(department.Name));
            });
        }


        // GET DEPARTMENT BY ID
        [Fact]
        public async Task GetByIdAsync_ShouldReturnDepartment()
        {
            // Arrange
            var departments = await _repository.GetAllAsync();

            Assert.NotEmpty(departments);

            var expectedId = departments.First().Id;

            // Act
            var result = await _repository.GetByIdAsync(expectedId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedId, result.Id);
        }


        // INSERT DEPARTMENT
        [Fact]
        public async Task AddAsync_ShouldInsertDepartment()
        {
            // Arrange
            var department = new EmployeeManagement.API.Entities.Department
            {
                Code = "T" + Guid.NewGuid().ToString("N").Substring(0, 4),
                Name = "Test Department",
                Description = "Repository Test",
                CreatedBy = "UnitTest"
            };

            // Act
            var result = await _repository.AddAsync(department);

            // Assert
            Assert.True(result > 0);
        }


        // UPDATE DEPARTMENT
        [Fact]
        public async Task UpdateAsync_ShouldUpdateDepartment()
        {
            // Arrange
            var departments = await _repository.GetAllAsync();

            Assert.NotEmpty(departments);

            var department = departments.First();

            department.Name = "Updated Test Department";
            department.Description = "Updated Repository Test";
            department.UpdatedBy = "UnitTest";

            // Act
            var result = await _repository.UpdateAsync(department);

            // Assert
            Assert.True(result);
        }


        // DELETE DEPARTMENT
        [Fact]
        public async Task DeleteAsync_ShouldDeleteDepartment()
        {
            // Arrange
            var department = new EmployeeManagement.API.Entities.Department
            {
                Code = "D" + Guid.NewGuid().ToString("N").Substring(0, 4),
                Name = "Delete Test Department",
                Description = "Delete Repository Test",
                CreatedBy = "UnitTest"
            };

            var insertedId = await _repository.AddAsync(department);

            Assert.True(insertedId > 0);

            // Act
            var result = await _repository.DeleteAsync(insertedId);

            // Assert
            Assert.True(result);

            var deletedDepartment = await _repository.GetByIdAsync(insertedId);

            Assert.Null(deletedDepartment);
        }


        // GET PAGED DEPARTMENTS
        [Fact]
        public async Task GetAllPagedAsync_ShouldReturnPagedDepartments()
        {
            // Arrange
            int pageNumber = 1;
            int pageSize = 10;

            // Act
            var result = await _repository.GetAllPagedAsync(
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
