using EmployeeManagement.DTOs;

namespace EmployeeManagement.Services
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleResponseDto>> GetAllAsync();
        Task<RoleResponseDto?> GetByIdAsync(int id);
        Task AddAsync(RoleRequestDto dto);
        Task UpdateAsync(int id, RoleRequestDto dto);
        Task DeleteAsync(int id);
    }
}
