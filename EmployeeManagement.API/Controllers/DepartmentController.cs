
using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;

        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }

        // 1. GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAll();
            return Ok(result);
        }

        // 2. GetById
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetById(id);

            if (result == null)
                return NotFound("Department not found");

            return Ok(result);
        }

        // 3. Create / Insert
        [HttpPost("Create")]
        public async Task<IActionResult> Insert(DepartmentDTO dto)
        {
            var result = await _service.Insert(dto);

            if (result <= 0)
                return BadRequest("Department insertion failed");

            return Ok(new
            {
                Message = "Department inserted successfully",
                Id = result
            });
        }

        // 4. Update
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, DepartmentDTO dto)
        {
            var result = await _service.Update(id, dto);

            if (result == 0)
                return NotFound("Department not found");

            return Ok("Department updated successfully");
        }

        // 5. Delete
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);

            if (result == 0)
                return NotFound("Department not found");

            return Ok("Department deleted successfully");
        }

        // 6. GetAllPaged
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber = 1,
            int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest("Invalid pagination values");

            var result = await _service.GetPaged(
                code, name, isActive, pageNumber, pageSize);

            return Ok(result);
        }
    }
}
