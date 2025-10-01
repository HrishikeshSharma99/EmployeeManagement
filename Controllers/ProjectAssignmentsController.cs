using EmployeeManagement.DTOs;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectAssignmentsController : ControllerBase
    {
        private readonly IProjectAssignmentService _service;
        public ProjectAssignmentsController(IProjectAssignmentService service) 
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        { 
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pa = await _service.GetByIdAsync(id);
            if (pa == null) return NotFound();
            return Ok(pa);
        }

        [HttpPost("GetAllProjectAssignments")]
        public async Task<IActionResult> Create(ProjectAssignmentRequestDto dto)
        {
            await _service.AddAsync(dto);
            return Ok();
        }

        [HttpPut("UpdateProjectAssignment{id}")]
        public async Task<IActionResult> Update(int id, ProjectAssignmentRequestDto dto)
        {
            
            await _service.UpdateAsync(id, dto);
            return Ok();
        }

        [HttpDelete("DeleteProjectAssignment{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }

        [HttpGet("GetAllProjectAssignmentsById{id}")]
        public async Task<IActionResult> GetByIdAll(int id)
        {
            var pa = await _service.GetByIdAllAsync(id);
            if (pa == null) return NotFound();
            return Ok(pa);
        }
    }

}
