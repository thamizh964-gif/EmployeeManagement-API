
using AutoMapper;
using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Entities;
using EmployeeManagement.API.Services;
using Moq;
using Xunit;

namespace EmployeeManagement.Service.Test
{
    public class EmployeeServiceTests
    {
        private readonly Mock<IEmployeeRepository> _repositoryMock;
        private readonly IMapper _mapper;
        private readonly EmployeeService _service;

        public EmployeeServiceTests()
        {
            _repositoryMock = new Mock<IEmployeeRepository>();

            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Employee, EmployeeDTO>();
                cfg.CreateMap<EmployeeDTO, Employee>();
            }, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

            _mapper = configuration.CreateMapper();

            _service = new EmployeeService(
                _repositoryMock.Object,
                _mapper);
        }

        private static EmployeeDTO CreateEmployeeDTO(int id = 1)
        {
            return new EmployeeDTO
            {
                Id = id,
                Code = "EMP001",
                Name = "Test Employee",
                Email = "test@gmail.com",
                DepartmentId = 1,
                IsActive = true
            };
        }

        private static Employee CreateEmployeeEntity(int id = 1)
        {
            return new Employee
            {
                Id = id,
                Code = "EMP001",
                Name = "Test Employee",
                Email = "test@gmail.com",
                DepartmentId = 1,
                IsActive = true
            };
        }

        // ADD EMPLOYEE

        [Fact]
        public async Task AddAsync_ShouldReturnEmployeeId_WhenEmployeeCreated()
        {
            var dto = CreateEmployeeDTO();

            _repositoryMock
                .Setup(x => x.AddAsync(It.IsAny<Employee>()))
                .ReturnsAsync(10);

            var result = await _service.AddAsync(dto);

            Assert.Equal(10, result);

            _repositoryMock.Verify(
                x => x.AddAsync(It.Is<Employee>(e =>
                    e.Code == dto.Code &&
                    e.Name == dto.Name &&
                    e.Email == dto.Email)),
                Times.Once);
        }

        [Fact]
        public async Task AddAsync_ShouldPropagateException_WhenRepositoryFails()
        {
            var dto = CreateEmployeeDTO();

            _repositoryMock
                .Setup(x => x.AddAsync(It.IsAny<Employee>()))
                .ThrowsAsync(new Exception("Insert failed"));

            var exception = await Assert.ThrowsAsync<Exception>(
                () => _service.AddAsync(dto));

            Assert.Equal("Insert failed", exception.Message);
        }

        // GET ALL EMPLOYEES

        [Fact]
        public async Task GetAllAsync_ShouldReturnMappedEmployees()
        {
            var employees = new List<Employee>
            {
                CreateEmployeeEntity(1),
                CreateEmployeeEntity(2)
            };

            _repositoryMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(employees);

            var result = (await _service.GetAllAsync()).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal("EMP001", result[0].Code);
            Assert.Equal("Test Employee", result[0].Name);

            _repositoryMock.Verify(
                x => x.GetAllAsync(),
                Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoEmployeesExist()
        {
            _repositoryMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(new List<Employee>());

            var result = await _service.GetAllAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldPropagateException_WhenRepositoryFails()
        {
            _repositoryMock
                .Setup(x => x.GetAllAsync())
                .ThrowsAsync(new Exception("Database error"));

            await Assert.ThrowsAsync<Exception>(
                () => _service.GetAllAsync());
        }

        // GET EMPLOYEE BY ID

        [Fact]
        public async Task GetByIdAsync_ShouldReturnMappedEmployee_WhenEmployeeExists()
        {
            var employee = CreateEmployeeEntity(1);

            _repositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(employee);

            var result = await _service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("EMP001", result.Code);
            Assert.Equal("Test Employee", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenEmployeeDoesNotExist()
        {
            _repositoryMock
                .Setup(x => x.GetByIdAsync(999))
                .ReturnsAsync((Employee?)null);

            var result = await _service.GetByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldPropagateException_WhenRepositoryFails()
        {
            _repositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ThrowsAsync(new Exception("Database error"));

            await Assert.ThrowsAsync<Exception>(
                () => _service.GetByIdAsync(1));
        }

        // UPDATE EMPLOYEE

        [Fact]
        public async Task UpdateAsync_ShouldReturnTrue_WhenEmployeeUpdated()
        {
            var dto = CreateEmployeeDTO();

            _repositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<Employee>()))
                .ReturnsAsync(true);

            var result = await _service.UpdateAsync(dto);

            Assert.True(result);

            _repositoryMock.Verify(
                x => x.UpdateAsync(It.Is<Employee>(e =>
                    e.Id == dto.Id &&
                    e.Name == dto.Name)),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalse_WhenEmployeeDoesNotExist()
        {
            var dto = CreateEmployeeDTO(999);

            _repositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<Employee>()))
                .ReturnsAsync(false);

            var result = await _service.UpdateAsync(dto);

            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAsync_ShouldPropagateException_WhenRepositoryFails()
        {
            var dto = CreateEmployeeDTO();

            _repositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<Employee>()))
                .ThrowsAsync(new Exception("Update failed"));

            await Assert.ThrowsAsync<Exception>(
                () => _service.UpdateAsync(dto));
        }

        // DELETE EMPLOYEE

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenEmployeeDeleted()
        {
            _repositoryMock
                .Setup(x => x.DeleteAsync(1))
                .ReturnsAsync(true);

            var result = await _service.DeleteAsync(1);

            Assert.True(result);

            _repositoryMock.Verify(
                x => x.DeleteAsync(1),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenEmployeeDoesNotExist()
        {
            _repositoryMock
                .Setup(x => x.DeleteAsync(999))
                .ReturnsAsync(false);

            var result = await _service.DeleteAsync(999);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ShouldPropagateException_WhenRepositoryFails()
        {
            _repositoryMock
                .Setup(x => x.DeleteAsync(1))
                .ThrowsAsync(new Exception("Delete failed"));

            await Assert.ThrowsAsync<Exception>(
                () => _service.DeleteAsync(1));
        }

        // GET ALL PAGED EMPLOYEES

        [Fact]
        public async Task GetAllPagedAsync_ShouldReturnMappedEmployees()
        {
            var repositoryResult = new PagedResultDto<Employee>
            {
                Data = new List<Employee>
                {
                    CreateEmployeeEntity(1),
                    CreateEmployeeEntity(2)
                },
                TotalRecords = 2
            };

            _repositoryMock
                .Setup(x => x.GetAllPagedAsync(
                    null, null, null, null, null, 1, 10))
                .ReturnsAsync(repositoryResult);

            var result = await _service.GetAllPagedAsync(
                null, null, null, null, null, 1, 10);

            Assert.Equal(2, result.TotalRecords);
            Assert.Equal(2, result.Data.Count());

            Assert.Equal("EMP001", result.Data.First().Code);

            _repositoryMock.Verify(
                x => x.GetAllPagedAsync(
                    null, null, null, null, null, 1, 10),
                Times.Once);
        }

        [Fact]
        public async Task GetAllPagedAsync_ShouldPassFilterParameters()
        {
            var repositoryResult = new PagedResultDto<Employee>
            {
                Data = new List<Employee>
                {
                    CreateEmployeeEntity(1)
                },
                TotalRecords = 1
            };

            _repositoryMock
                .Setup(x => x.GetAllPagedAsync(
                    "EMP001",
                    "Test",
                    "test@gmail.com",
                    1,
                    true,
                    1,
                    10))
                .ReturnsAsync(repositoryResult);

            var result = await _service.GetAllPagedAsync(
                "EMP001",
                "Test",
                "test@gmail.com",
                1,
                true,
                1,
                10);

            Assert.Equal(1, result.TotalRecords);
            Assert.Single(result.Data);
        }

        [Fact]
        public async Task GetAllPagedAsync_ShouldReturnEmptyList_WhenNoEmployeesExist()
        {
            var repositoryResult = new PagedResultDto<Employee>
            {
                Data = new List<Employee>(),
                TotalRecords = 0
            };

            _repositoryMock
                .Setup(x => x.GetAllPagedAsync(
                    null, null, null, null, null, 1, 10))
                .ReturnsAsync(repositoryResult);

            var result = await _service.GetAllPagedAsync(
                null, null, null, null, null, 1, 10);

            Assert.Empty(result.Data);
            Assert.Equal(0, result.TotalRecords);
        }

        [Fact]
        public async Task GetAllPagedAsync_ShouldPropagateException_WhenRepositoryFails()
        {
            _repositoryMock
                .Setup(x => x.GetAllPagedAsync(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<int?>(),
                    It.IsAny<bool?>(),
                    It.IsAny<int>(),
                    It.IsAny<int>()))
                .ThrowsAsync(new Exception("Paging failed"));

            await Assert.ThrowsAsync<Exception>(
                () => _service.GetAllPagedAsync(
                    null, null, null, null, null, 1, 10));
        }
    }
}
