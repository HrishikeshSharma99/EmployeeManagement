using EmployeeManagement.DTOs;
using EmployeeManagement.Entities;

namespace EmployeeManagement.Services
{
    public interface IEmployeeRoleService
    {
        Task<IEnumerable<EmployeeRoleResponseDto?>> GetAllAsync();
        Task AddAsync(EmployeeRoleRequestDto dto);
        Task DeleteAsync(int employeeId, int roleId);
        Task<EmployeeRoleResponseDto?> GetByIdAsync(int id);
    }
}
