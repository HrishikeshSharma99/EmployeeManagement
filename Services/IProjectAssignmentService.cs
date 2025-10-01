using EmployeeManagement.DTOs;

namespace EmployeeManagement.Services
{
    public interface IProjectAssignmentService
    {
        Task<IEnumerable<ProjectAssignmentResponseDto>> GetAllAsync();
        Task<ProjectAssignmentResponseDto?> GetByIdAsync(int id);
        Task AddAsync(ProjectAssignmentRequestDto dto);
        Task UpdateAsync(int id, ProjectAssignmentRequestDto dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<ProjectAssignmentResponseDto>> GetByIdAllAsync(int id);
    }
}
