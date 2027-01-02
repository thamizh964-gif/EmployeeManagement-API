
using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.Controllers;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace EmployeeManagementAPI_Test
{
    public class DepartmentControllerTests
    {
        private readonly Mock<IDepartmentService> _serviceMock;
        private readonly DepartmentController _controller;

        public DepartmentControllerTests()
        {
            _serviceMock = new Mock<IDepartmentService>();

            _controller = new DepartmentController(
                _serviceMock.Object);
        }

        // GET ALL
        [Fact]
        public async Task GetAll_ReturnsOkResult()
        {
            var departments = new List<DepartmentDTO>
            {
                new DepartmentDTO
                {
                    Id = 1,
                    Code = "IT",
                    Name = "Information Technology"
                }
            };

            _serviceMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(departments);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<IEnumerable<DepartmentDTO>>>(
                    okResult.Value);

            Assert.True(response.Success);
            Assert.Single(response.Data!);
            Assert.Equal(1, response.TotalRecords);
        }

        [Fact]
        public async Task GetAll_Exception_Returns500()
        {
            _serviceMock
                .Setup(x => x.GetAllAsync())
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.GetAll();

            var statusResult =
                Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, statusResult.StatusCode);
        }

        // GET BY ID
        [Fact]
        public async Task GetById_ValidId_ReturnsOkResult()
        {
            var department = new DepartmentDTO
            {
                Id = 1,
                Code = "IT",
                Name = "Information Technology"
            };

            _serviceMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(department);

            var result = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<DepartmentDTO>>(
                    okResult.Value);

            Assert.True(response.Success);
            Assert.Equal(1, response.Data!.Id);
        }

        [Fact]
        public async Task GetById_InvalidId_ReturnsNotFound()
        {
            _serviceMock
                .Setup(x => x.GetByIdAsync(99))
                .ReturnsAsync((DepartmentDTO?)null);

            var result = await _controller.GetById(99);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetById_Exception_Returns500()
        {
            _serviceMock
                .Setup(x => x.GetByIdAsync(1))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.GetById(1);

            var statusResult =
                Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, statusResult.StatusCode);
        }

        // CREATE
        [Fact]
        public async Task Create_ValidDepartment_ReturnsOkResult()
        {
            var dto = new DepartmentDTO
            {
                Code = "IT",
                Name = "Information Technology"
            };

            _serviceMock
                .Setup(x => x.AddAsync(dto))
                .ReturnsAsync(1);

            var result = await _controller.Create(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<int>>(okResult.Value);

            Assert.True(response.Success);
            Assert.Equal(1, response.Data);
        }

        [Fact]
        public async Task Create_Exception_Returns500()
        {
            var dto = new DepartmentDTO
            {
                Code = "IT",
                Name = "Information Technology"
            };

            _serviceMock
                .Setup(x => x.AddAsync(dto))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.Create(dto);

            var statusResult =
                Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, statusResult.StatusCode);
        }

        // UPDATE
        [Fact]
        public async Task Update_ValidDepartment_ReturnsOkResult()
        {
            var dto = new DepartmentDTO
            {
                Code = "IT",
                Name = "Information Technology"
            };

            _serviceMock
                .Setup(x => x.UpdateAsync(
                    It.Is<DepartmentDTO>(x => x.Id == 1)))
                .ReturnsAsync(true);

            var result = await _controller.Update(1, dto);

            Assert.IsType<OkObjectResult>(result);
            Assert.Equal(1, dto.Id);
        }

        [Fact]
        public async Task Update_InvalidId_ReturnsNotFound()
        {
            var dto = new DepartmentDTO
            {
                Code = "IT",
                Name = "Information Technology"
            };

            _serviceMock
                .Setup(x => x.UpdateAsync(
                    It.IsAny<DepartmentDTO>()))
                .ReturnsAsync(false);

            var result = await _controller.Update(99, dto);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Update_Exception_Returns500()
        {
            var dto = new DepartmentDTO();

            _serviceMock
                .Setup(x => x.UpdateAsync(
                    It.IsAny<DepartmentDTO>()))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.Update(1, dto);

            var statusResult =
                Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, statusResult.StatusCode);
        }

        // DELETE
        [Fact]
        public async Task Delete_ValidId_ReturnsOkResult()
        {
            _serviceMock
                .Setup(x => x.DeleteAsync(1))
                .ReturnsAsync(true);

            var result = await _controller.Delete(1);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Delete_InvalidId_ReturnsNotFound()
        {
            _serviceMock
                .Setup(x => x.DeleteAsync(99))
                .ReturnsAsync(false);

            var result = await _controller.Delete(99);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Delete_Exception_Returns500()
        {
            _serviceMock
                .Setup(x => x.DeleteAsync(1))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.Delete(1);

            var statusResult =
                Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, statusResult.StatusCode);
        }

        // GET ALL PAGED
        [Fact]
        public async Task GetAllPaged_ValidRequest_ReturnsOkResult()
        {
            var departments = new List<DepartmentDTO>
            {
                new DepartmentDTO
                {
                    Id = 1,
                    Code = "IT",
                    Name = "Information Technology"
                }
            };

            var pagedResult = new PagedResultDto<DepartmentDTO>
            {
                Data = departments,
                TotalRecords = 1
            };

            _serviceMock
                .Setup(x => x.GetAllPagedAsync(
                    "IT", null, true, 1, 10))
                .ReturnsAsync(pagedResult);

            var result = await _controller.GetAllPaged(
                "IT", null, true, 1, 10);

            var okResult = Assert.IsType<OkObjectResult>(result);

            var response =
                Assert.IsType<ApiResponse<IEnumerable<DepartmentDTO>>>(
                    okResult.Value);

            Assert.True(response.Success);
            Assert.Single(response.Data!);
            Assert.Equal(1, response.TotalRecords);
        }

        [Fact]
        public async Task GetAllPaged_Exception_Returns500()
        {
            _serviceMock
                .Setup(x => x.GetAllPagedAsync(
                    null, null, null, 1, 10))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.GetAllPaged(
                null, null, null, 1, 10);

            var statusResult =
                Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, statusResult.StatusCode);
        }
    }
}
