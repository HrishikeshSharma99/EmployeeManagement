using EmployeeManagement.DTOs;
using EmployeeManagement.Entities;

namespace EmployeeManagement.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task AddAsync(Employee employee);
        Task<int> MaxEmployeeIdAsync();
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int id);
        Task InsertCustomerAsync(CustomerRequest customer);
        Task<Employee?> GetEmployeeWithDetailsAsync(int id);
        Task<EmployeeFullInfoResponse?> GetEmployeeWithDetailsLinqAsync(int id);
        Task<EmployeeFullInfoResponse?> GetEmployeeWithDetailsByGroupAsync(int id);
        Task<IEnumerable<EmployeeFullInfoResponse>> GetEmployeeWithDetailsLambdaAsync();
        Task<IEnumerable<EmployeeFullInfoResponse>> GetEmployeeWithDetailsLeftJoinAsync();
        Task<EmployeeFullInfoResponse?> GetEmployeeWithDetailsByIdLeftJoinAsync(int id);
        Task<IEnumerable<EmployeeFullInfoResponse?>> GetEmployeeWithDetailsByNameLeftJoinAsync(string keyword);
    }
}
