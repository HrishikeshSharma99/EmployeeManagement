using EmployeeManagement.DTOs;

namespace EmployeeManagement.Services
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentResponseDto>> GetAllAsync();
        Task<DepartmentResponseDto?> GetByIdAsync(int id);
        Task AddAsync(DepartmentRequestDto dto);
        Task UpdateAsync(int id, DepartmentRequestDto dto);
        Task DeleteAsync(int id);
    }
}
