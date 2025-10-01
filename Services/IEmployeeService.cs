using EmployeeManagement.DTOs;
using EmployeeManagement.Entities;

namespace EmployeeManagement.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeResponseDto>> GetAllAsync();
        Task<EmployeeResponseDto?> GetByIdAsync(int id);
        Task AddAsync(EmployeeRequestDto dto);
        Task UpdateAsync(int id, EmployeeUpdateRequestDto dto);
        Task DeleteAsync(int id);
        Task InsertCustomerAsync(CustomerRequest customer);
        Task<EmployeeFullInfoResponse?> GetEmployeeFullInfoAsync(int id);
        Task<EmployeeFullInfoResponse?> GetEmployeeDetailsAsync(int id);
        Task<EmployeeFullInfoResponse?> GetEmployeeDetailsByGroupAsync(int id);
        Task<IEnumerable<EmployeeFullInfoResponse?>> GetEmployeeWithDetailsLambdaAsync();
        Task<IEnumerable<EmployeeFullInfoResponse?>> GetEmployeeWithDetailsLeftJoinAsync();
        Task<EmployeeFullInfoResponse?> GetEmployeeWithDetailsByIdLeftJoinAsync(int id);
        Task<IEnumerable<EmployeeFullInfoResponse?>> GetEmployeeWithDetailsByNameLeftJoinAsync(string Key);
    }
}
