using EmployeeManagement.DTOs;
using EmployeeManagement.Entities;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class EmployeeRoleService : IEmployeeRoleService
    {
        private readonly IEmployeeRoleRepository _repo;
        public EmployeeRoleService(IEmployeeRoleRepository repo) 
        {
            _repo = repo; 
        }

        public async Task<IEnumerable<EmployeeRoleResponseDto?>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();

            return list.Select(er => new EmployeeRoleResponseDto
            {
                EmployeeName = er.Employee.FirstName + " " + er.Employee.LastName,
                RoleName = er.Role.Name
            });
        }

        public async Task AddAsync(EmployeeRoleRequestDto dto)
        {
            await _repo.AddAsync(new EmployeeRole
            {
                EmployeeId = dto.EmployeeId,
                RoleId = dto.RoleId
            });
        }

        public async Task DeleteAsync(int employeeId, int roleId)
        { 
            await _repo.DeleteAsync(employeeId, roleId);
        }


        public async Task<EmployeeRoleResponseDto?> GetByIdAsync(int id)
        {
            var er = await _repo.GetByIdAsync(id);
            if (er == null) return null;

            return new EmployeeRoleResponseDto
            {
                EmployeeName = ($"{er.Employee.FirstName} {er.Employee.LastName}"),
                RoleName = er.Role.Name
            };
        }

    }
}

