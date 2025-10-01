using EmployeeManagement.DTOs;
using EmployeeManagement.Entities;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class ProjectAssignmentService : IProjectAssignmentService
    {
        private readonly IProjectAssignmentRepository _repo;
        public ProjectAssignmentService(IProjectAssignmentRepository repo) 
        {
            _repo = repo; 
        }
            
        public async Task<IEnumerable<ProjectAssignmentResponseDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(pa => new ProjectAssignmentResponseDto
            {
                Id = pa.Id,
                EmployeeName = pa.Employee.FirstName + " " + pa.Employee.LastName,
                ProjectName = pa.Project.ProjectName,
                AssignedDate = pa.AssignedDate
            });
        }

        public async Task<ProjectAssignmentResponseDto?> GetByIdAsync(int id)
        {
            var pa = await _repo.GetByIdAsync(id);
            if (pa == null) return null;
            return new ProjectAssignmentResponseDto
            {
                Id = pa.Id,
                EmployeeName = pa.Employee.FirstName + " " + pa.Employee.LastName,
                ProjectName = pa.Project.ProjectName,
                AssignedDate = pa.AssignedDate
            };
        }

        public async Task AddAsync(ProjectAssignmentRequestDto dto)
        {
            await _repo.AddAsync(new ProjectAssignment
            {
                EmployeeId = dto.EmployeeId,
                ProjectId = dto.ProjectId,
                AssignedDate = dto.AssignedDate
            });
        }
        public async Task UpdateAsync(int id, ProjectAssignmentRequestDto dto)
        {
            var pa = await _repo.GetByIdAsync(id);
            if (pa == null) return;
            pa.EmployeeId = dto.EmployeeId;
            pa.ProjectId = dto.ProjectId;
            pa.AssignedDate = dto.AssignedDate;
            await _repo.UpdateAsync(pa);
        }

        public async Task DeleteAsync(int id)
        { 
            await _repo.DeleteAsync(id);
        }

        public async Task<IEnumerable<ProjectAssignmentResponseDto>> GetByIdAllAsync(int id)
        {
            var assignments = await _repo.GetByIdAllAsync(id);

            if (assignments == null || !assignments.Any())
                return Enumerable.Empty<ProjectAssignmentResponseDto>();

            return assignments.Select(pa => new ProjectAssignmentResponseDto
            {
                Id = pa.Id,
                EmployeeName = pa.Employee.FirstName + " " + pa.Employee.LastName,
                ProjectName = pa.Project.ProjectName,
                AssignedDate = pa.AssignedDate
            });
        }
    }
}
