using EmployeeManagement.DTOs;

namespace EmployeeManagement.Services
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectResponseDto>> GetAllAsync();
        Task<ProjectResponseDto> GetByIdAsync(int id);
        Task AddAsync(ProjectRequestDto dto);
        Task UpdateAsync(int id, ProjectRequestDto dto);
        Task DeleteAsync(int id);  
    }
}
