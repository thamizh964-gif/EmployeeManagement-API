
using EmployeeManagement.API.Contracts;
using EmployeeManagement.API.DTO;
using EmployeeManagement.API.Interfaces;
using EmployeeManagement.API.Models;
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
            try
            {
                var result = await _service.GetAll();

                return Ok(new ApiResponse<IEnumerable<DepartmentDTO>>
                {
                    Success = true,
                    Message = "Departments retrieved successfully",
                    Data = result,
                    TotalRecords = result.Count()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error retrieving departments",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        // 2. GetById
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetById(id);

                if (result == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Department not found",
                        TotalRecords = 0
                    });
                }

                return Ok(new ApiResponse<DepartmentDTO>
                {
                    Success = true,
                    Message = "Department retrieved successfully",
                    Data = result,
                    TotalRecords = 1
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error retrieving department",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        // 3. Create / Insert
        [HttpPost("Create")]
        public async Task<IActionResult> Insert(DepartmentDTO dto)
        {
            try
            {
                var result = await _service.Insert(dto);

                if (result <= 0)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Department insertion failed",
                        TotalRecords = 0
                    });
                }

                return Ok(new ApiResponse<int>
                {
                    Success = true,
                    Message = "Department inserted successfully",
                    Data = result,
                    TotalRecords = 1
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error inserting department",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        // 4. Update
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, DepartmentDTO dto)
        {
            try
            {
                var result = await _service.Update(id, dto);

                if (result == 0)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Department not found",
                        TotalRecords = 0
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Department updated successfully",
                    TotalRecords = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error updating department",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        // 5. Delete
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.Delete(id);

                if (result == 0)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Department not found",
                        TotalRecords = 0
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Department deleted successfully",
                    TotalRecords = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error deleting department",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        // 6. GetPaged
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged(
            string? code,
            string? name,
            bool? isActive,
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {
                if (pageNumber < 1 || pageSize < 1)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Invalid pagination values",
                        TotalRecords = 0
                    });
                }

                var result = await _service.GetPaged(
                    code, name, isActive, pageNumber, pageSize);

                return Ok(new ApiResponse<IEnumerable<DepartmentDTO>>
                {
                    Success = true,
                    Message = "Departments retrieved successfully",
                    Data = result.Data,
                    TotalRecords = result.TotalRecords
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error retrieving departments",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }
    }
}
