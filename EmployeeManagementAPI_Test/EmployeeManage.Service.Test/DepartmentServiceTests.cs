
using AutoMapper;
using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;
using EmployeeManagement.API.Services;
using Moq;
using Xunit;

namespace EmployeeManagementAPI_Test.EmployeeManage.Service.Test
{
    public class DepartmentServiceTests
    {
        private readonly Mock<IDepartmentRepository> _repositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly DepartmentService _service;

        public DepartmentServiceTests()
        {
            _repositoryMock = new Mock<IDepartmentRepository>();
            _mapperMock = new Mock<IMapper>();

            _service = new DepartmentService(
                _repositoryMock.Object,
                _mapperMock.Object);
        }

        // ADD DEPARTMENT
        [Fact]
        public async Task AddAsync_ValidDepartment_ReturnsDepartmentId()
        {
            // Arrange
            var dto = new DepartmentDTO
            {
                Code = "IT",
                Name = "Information Technology",
                CreatedBy = "Admin"
            };

            var entity = new Department
            {
                Code = "IT",
                Name = "Information Technology",
                CreatedBy = "Admin"
            };

            _mapperMock
                .Setup(x => x.Map<Department>(dto))
                .Returns(entity);

            _repositoryMock
                .Setup(x => x.AddAsync(entity))
                .ReturnsAsync(1);

            // Act
            var result = await _service.AddAsync(dto);

            // Assert
            Assert.Equal(1, result);
        }

        // GET ALL DEPARTMENTS
        [Fact]
        public async Task GetAllAsync_ReturnsDepartmentList()
        {
            // Arrange
            var entities = new List<Department>
            {
                new Department
                {
                    Id = 1,
                    Code = "IT",
                    Name = "Information Technology"
                }
            };

            var dtos = new List<DepartmentDTO>
            {
                new DepartmentDTO
                {
                    Id = 1,
                    Code = "IT",
                    Name = "Information Technology"
                }
            };

            _repositoryMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(entities);

            _mapperMock
                .Setup(x => x.Map<IEnumerable<DepartmentDTO>>(entities))
                .Returns(dtos);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }

        // GET DEPARTMENT BY ID
        [Fact]
        public async Task GetByIdAsync_ValidId_ReturnsDepartment()
        {
            // Arrange
            var entity = new Department
            {
                Id = 1,
                Code = "IT",
                Name = "Information Technology"
            };

            var dto = new DepartmentDTO
            {
                Id = 1,
                Code = "IT",
                Name = "Information Technology"
            };

            _repositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(entity);

            _mapperMock
                .Setup(x => x.Map<DepartmentDTO>(entity))
                .Returns(dto);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("IT", result.Code);
        }

        [Fact]
        public async Task GetByIdAsync_InvalidId_ReturnsNull()
        {
            // Arrange
            _repositoryMock
                .Setup(x => x.GetByIdAsync(99))
                .ReturnsAsync((Department?)null);

            // Act
            var result = await _service.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }

        // UPDATE DEPARTMENT
        [Fact]
        public async Task UpdateAsync_ValidDepartment_ReturnsTrue()
        {
            // Arrange
            var dto = new DepartmentDTO
            {
                Id = 1,
                Code = "IT",
                Name = "Information Technology",
                UpdatedBy = "Admin"
            };

            var entity = new Department
            {
                Id = 1,
                Code = "IT",
                Name = "Information Technology",
                UpdatedBy = "Admin"
            };

            _mapperMock
                .Setup(x => x.Map<Department>(dto))
                .Returns(entity);

            _repositoryMock
                .Setup(x => x.UpdateAsync(entity))
                .ReturnsAsync(true);

            // Act
            var result = await _service.UpdateAsync(dto);

            // Assert
            Assert.True(result);
        }

        // DELETE DEPARTMENT
        [Fact]
        public async Task DeleteAsync_ValidId_ReturnsTrue()
        {
            // Arrange
            _repositoryMock
                .Setup(x => x.DeleteAsync(1))
                .ReturnsAsync(true);

            // Act
            var result = await _service.DeleteAsync(1);

            // Assert
            Assert.True(result);
        }

        // GET PAGED DEPARTMENTS
        [Fact]
        public async Task GetAllPagedAsync_ValidRequest_ReturnsPagedDepartments()
        {
            // Arrange
            var entities = new List<Department>
            {
                new Department
                {
                    Id = 1,
                    Code = "IT",
                    Name = "Information Technology"
                }
            };

            var dtos = new List<DepartmentDTO>
            {
                new DepartmentDTO
                {
                    Id = 1,
                    Code = "IT",
                    Name = "Information Technology"
                }
            };

            var repositoryResult = new PagedResultDto<Department>
            {
                Data = entities,
                TotalRecords = 1
            };

            _repositoryMock
                .Setup(x => x.GetAllPagedAsync(
                    "IT", null, true, 1, 10))
                .ReturnsAsync(repositoryResult);

            _mapperMock
                .Setup(x => x.Map<IEnumerable<DepartmentDTO>>(entities))
                .Returns(dtos);

            // Act
            var result = await _service.GetAllPagedAsync(
                "IT", null, true, 1, 10);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result.Data);
            Assert.Equal(1, result.TotalRecords);
        }
    }
}
