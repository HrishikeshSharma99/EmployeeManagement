using EmployeeManagement.DTOs;
using EmployeeManagement.Entities;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _repo;
        public ProjectService(IProjectRepository repo) 
        {
            _repo = repo; 
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(p => new ProjectResponseDto 
            {
                Id = p.Id,
                ProjectName = p.ProjectName 
            });
        }

        public async Task<ProjectResponseDto> GetByIdAsync(int id)
        {
            var p = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Project with ID {id} not found.");

            return new ProjectResponseDto
            {
                Id = p.Id,
                ProjectName = p.ProjectName
            };
        }

        public async Task AddAsync(ProjectRequestDto dto)
        {
            await _repo.AddAsync(new Project { ProjectName = dto.ProjectName });

        }
        public async Task UpdateAsync(int id, ProjectRequestDto dto)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return;
            p.ProjectName = dto.ProjectName;
            await _repo.UpdateAsync(p);
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
