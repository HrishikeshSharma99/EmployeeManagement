using EmployeeManagement.DTOs;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _service;
        public ProjectsController(IProjectService service) 
        {
            _service = service;
        }

        [HttpGet("GetAllProjects")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("GetProjectById{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var proj = await _service.GetByIdAsync(id);
            if (proj == null) return NotFound();
            return Ok(proj);
        }

        [HttpPost("AddProject")]
        public async Task<IActionResult> Create(ProjectRequestDto dto)
        {
            await _service.AddAsync(dto);
            return Ok();
        }

        [HttpPut("UpdateProject{id}")]
        public async Task<IActionResult> Update(int id, ProjectRequestDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok();
        }

        [HttpDelete("DeleteProject{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }
    }

}
