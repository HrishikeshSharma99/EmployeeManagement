using EmployeeManagement.DTOs;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _service;
        public DepartmentsController(IDepartmentService service) { _service = service; }

        [HttpGet("GetAllDepartment")]
        public async Task<IActionResult> GetAll()
        { 
            var obj = await _service.GetAllAsync();
            return Ok(obj);
        } 

        [HttpGet("GetAllDepartmentById{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dept = await _service.GetByIdAsync(id);
            if (dept == null) return NotFound();
            return Ok(dept);
        }

        [HttpPost("AddDepartment")]
        public async Task<IActionResult> Create(DepartmentRequestDto dto)
        {
            await _service.AddAsync(dto);
            return Ok();
        }

        [HttpPut("UpdateDepartmentById{id}")]
        public async Task<IActionResult> Update(int id, DepartmentRequestDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok();
        }

        [HttpDelete("Delete{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }
    }

}
