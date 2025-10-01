using EmployeeManagement.DTOs;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeRolesController : ControllerBase
    {
        private readonly IEmployeeRoleService _service;
        public EmployeeRolesController(IEmployeeRoleService service) 
        {
            _service = service; 
        }

        [HttpGet("GetAllEmployeeRole")]
        public async Task<IActionResult> GetAll()
        { 
            return Ok(await _service.GetAllAsync());
        } 

        [HttpPost("AddEmployeeRole")]
        public async Task<IActionResult> Create(EmployeeRoleRequestDto dto)
        {
            await _service.AddAsync(dto);
            return Ok();
        }

        [HttpDelete("DeleteEmployeeRole{employeeId}/{roleId}")]
        public async Task<IActionResult> Delete(int employeeId, int roleId)
        {
            await _service.DeleteAsync(employeeId, roleId);
            return Ok();
        }


        [HttpGet("GetEmployeeRoleById{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }
    }

}
