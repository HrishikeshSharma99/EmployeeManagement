using EmployeeManagement.Entities;

namespace EmployeeManagement.Repositories
{
    public interface IProjectAssignmentRepository
    {
        Task<IEnumerable<ProjectAssignment>> GetAllAsync();
        Task<ProjectAssignment?> GetByIdAsync(int id);
        Task AddAsync(ProjectAssignment pa);
        Task UpdateAsync(ProjectAssignment pa);
        Task DeleteAsync(int id);
        Task<IEnumerable<ProjectAssignment>> GetByIdAllAsync(int employeeId);
    }
}
