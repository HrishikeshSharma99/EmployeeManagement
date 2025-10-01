using EmployeeManagement.Entities;

namespace EmployeeManagement.Repositories
{
    public interface IEmployeeRoleRepository
    {
        Task<IEnumerable<EmployeeRole>> GetAllAsync();
        Task<EmployeeRole?> GetByIdsAsync(int employeeId, int roleId);
        Task AddAsync(EmployeeRole er);
        Task DeleteAsync(int employeeId, int roleId);
        Task<EmployeeRole?> GetByIdAsync(int id);
    }
}
