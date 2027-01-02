
using EmployeeManagement.API.Controllers;
using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace EmployeeManagement.Controller.Test
{
    public class EmployeeControllerTests
    {
        private readonly Mock<IEmployeeService> _serviceMock;
        private readonly EmployeeController _controller;

        public EmployeeControllerTests()
        {
            _serviceMock = new Mock<IEmployeeService>();
            _controller = new EmployeeController(_serviceMock.Object);
        }

        private static EmployeeDTO CreateEmployee(int id = 1)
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

        // GET ALL

        [Fact]
        public async Task GetAll_ShouldReturnOk_WhenEmployeesExist()
        {
            var employees = new List<EmployeeDTO>
            {
                CreateEmployee(1),
                CreateEmployee(2)
            };

            _serviceMock.Setup(x => x.GetAllAsync())
                .ReturnsAsync(employees);

            var result = await _controller.GetAll();

            var ok = Assert.IsType<OkObjectResult>(result);
            var response =
                Assert.IsType<ApiResponse<IEnumerable<EmployeeDTO>>>(ok.Value);

            Assert.True(response.Success);
            Assert.Equal(2, response.TotalRecords);
            Assert.Equal(2, response.Data.Count());
        }

        [Fact]
        public async Task GetAll_ShouldReturnEmptyList_WhenNoEmployeesExist()
        {
            _serviceMock.Setup(x => x.GetAllAsync())
                .ReturnsAsync(new List<EmployeeDTO>());

            var result = await _controller.GetAll();

            var ok = Assert.IsType<OkObjectResult>(result);
            var response =
                Assert.IsType<ApiResponse<IEnumerable<EmployeeDTO>>>(ok.Value);

            Assert.True(response.Success);
            Assert.Empty(response.Data);
            Assert.Equal(0, response.TotalRecords);
        }

        [Fact]
        public async Task GetAll_ShouldReturn500_WhenServiceThrowsException()
        {
            _serviceMock.Setup(x => x.GetAllAsync())
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.GetAll();

            var error = Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, error.StatusCode);

            var response =
                Assert.IsType<ApiResponse<string>>(error.Value);

            Assert.False(response.Success);
            Assert.Equal("Error retrieving employees", response.Message);
            Assert.Equal("Database error", response.Error!.Details);
        }

        // GET BY ID

        [Fact]
        public async Task GetById_ShouldReturnOk_WhenEmployeeExists()
        {
            var employee = CreateEmployee();

            _serviceMock.Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(employee);

            var result = await _controller.GetById(1);

            var ok = Assert.IsType<OkObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<EmployeeDTO>>(ok.Value);

            Assert.True(response.Success);
            Assert.Equal(1, response.Data.Id);
            Assert.Equal("Test Employee", response.Data.Name);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenEmployeeDoesNotExist()
        {
            _serviceMock.Setup(x => x.GetByIdAsync(999))
                .ReturnsAsync((EmployeeDTO?)null);

            var result = await _controller.GetById(999);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<string>>(notFound.Value);

            Assert.False(response.Success);
            Assert.Equal("Employee not found", response.Message);
        }

        [Fact]
        public async Task GetById_ShouldReturn500_WhenServiceThrowsException()
        {
            _serviceMock.Setup(x => x.GetByIdAsync(1))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.GetById(1);

            var error = Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, error.StatusCode);
        }

        // CREATE

        [Fact]
        public async Task Create_ShouldReturnOk_WhenEmployeeCreated()
        {
            var dto = CreateEmployee();

            _serviceMock.Setup(x => x.AddAsync(dto))
                .ReturnsAsync(10);

            var result = await _controller.Create(dto);

            var ok = Assert.IsType<OkObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<int>>(ok.Value);

            Assert.True(response.Success);
            Assert.Equal(10, response.Data);
            Assert.Equal("Employee created successfully", response.Message);
        }

        [Fact]
        public async Task Create_ShouldReturn500_WhenServiceThrowsException()
        {
            var dto = CreateEmployee();

            _serviceMock.Setup(x => x.AddAsync(dto))
                .ThrowsAsync(new Exception("Insert failed"));

            var result = await _controller.Create(dto);

            var error = Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, error.StatusCode);

            var response =
                Assert.IsType<ApiResponse<string>>(error.Value);

            Assert.False(response.Success);
            Assert.Equal("Error creating employee", response.Message);
        }

        // UPDATE

        [Fact]
        public async Task Update_ShouldReturnOk_WhenEmployeeUpdated()
        {
            var dto = CreateEmployee(1);

            _serviceMock.Setup(x => x.UpdateAsync(
                It.Is<EmployeeDTO>(e => e.Id == 1)))
                .ReturnsAsync(true);

            var result = await _controller.Update(1, dto);

            var ok = Assert.IsType<OkObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<string>>(ok.Value);

            Assert.True(response.Success);
            Assert.Equal("Employee updated successfully", response.Message);

            Assert.Equal(1, dto.Id);
        }

        [Fact]
        public async Task Update_ShouldReturnNotFound_WhenEmployeeDoesNotExist()
        {
            var dto = CreateEmployee(999);

            _serviceMock.Setup(x => x.UpdateAsync(
                It.IsAny<EmployeeDTO>()))
                .ReturnsAsync(false);

            var result = await _controller.Update(999, dto);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<string>>(notFound.Value);

            Assert.False(response.Success);
            Assert.Equal("Employee not found", response.Message);
        }

        [Fact]
        public async Task Update_ShouldReturn500_WhenServiceThrowsException()
        {
            var dto = CreateEmployee();

            _serviceMock.Setup(x => x.UpdateAsync(
                It.IsAny<EmployeeDTO>()))
                .ThrowsAsync(new Exception("Update failed"));

            var result = await _controller.Update(1, dto);

            var error = Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, error.StatusCode);
        }

        // DELETE

        [Fact]
        public async Task Delete_ShouldReturnOk_WhenEmployeeDeleted()
        {
            _serviceMock.Setup(x => x.DeleteAsync(1))
                .ReturnsAsync(true);

            var result = await _controller.Delete(1);

            var ok = Assert.IsType<OkObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<string>>(ok.Value);

            Assert.True(response.Success);
            Assert.Equal("Employee deleted successfully", response.Message);
        }

        [Fact]
        public async Task Delete_ShouldReturnNotFound_WhenEmployeeDoesNotExist()
        {
            _serviceMock.Setup(x => x.DeleteAsync(999))
                .ReturnsAsync(false);

            var result = await _controller.Delete(999);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<string>>(notFound.Value);

            Assert.False(response.Success);
            Assert.Equal("Employee not found", response.Message);
        }

        [Fact]
        public async Task Delete_ShouldReturn500_WhenServiceThrowsException()
        {
            _serviceMock.Setup(x => x.DeleteAsync(1))
                .ThrowsAsync(new Exception("Delete failed"));

            var result = await _controller.Delete(1);

            var error = Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, error.StatusCode);
        }

        // GET ALL PAGED

        [Fact]
        public async Task GetAllPaged_ShouldReturnOk_WhenEmployeesExist()
        {
            var pagedResult = new PagedResultDto<EmployeeDTO>
            {
                Data = new List<EmployeeDTO>
                {
                    CreateEmployee(1),
                    CreateEmployee(2)
                },
                TotalRecords = 2
            };

            _serviceMock.Setup(x => x.GetAllPagedAsync(
                null, null, null, null, null, 1, 10))
                .ReturnsAsync(pagedResult);

            var result = await _controller.GetAllPaged(
                null, null, null, null, null, 1, 10);

            var ok = Assert.IsType<OkObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<IEnumerable<EmployeeDTO>>>(ok.Value);

            Assert.True(response.Success);
            Assert.Equal(2, response.TotalRecords);
            Assert.Equal(2, response.Data.Count());
        }

        [Fact]
        public async Task GetAllPaged_ShouldPassFilterParameters()
        {
            var pagedResult = new PagedResultDto<EmployeeDTO>
            {
                Data = new List<EmployeeDTO> { CreateEmployee() },
                TotalRecords = 1
            };

            _serviceMock.Setup(x => x.GetAllPagedAsync(
                "EMP001", "Test", "test@gmail.com", 1, true, 1, 10))
                .ReturnsAsync(pagedResult);

            var result = await _controller.GetAllPaged(
                "EMP001", "Test", "test@gmail.com", 1, true, 1, 10);

            var ok = Assert.IsType<OkObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<IEnumerable<EmployeeDTO>>>(ok.Value);

            Assert.True(response.Success);
            Assert.Single(response.Data);

            _serviceMock.Verify(x => x.GetAllPagedAsync(
                "EMP001", "Test", "test@gmail.com", 1, true, 1, 10),
                Times.Once);
        }

        [Fact]
        public async Task GetAllPaged_ShouldReturn500_WhenServiceThrowsException()
        {
            _serviceMock.Setup(x => x.GetAllPagedAsync(
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<int?>(),
                It.IsAny<bool?>(),
                It.IsAny<int>(),
                It.IsAny<int>()))
                .ThrowsAsync(new Exception("Paging failed"));

            var result = await _controller.GetAllPaged(
                null, null, null, null, null, 1, 10);

            var error = Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, error.StatusCode);
        }
    }
}
