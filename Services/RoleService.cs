using EmployeeManagement.DTOs;
using EmployeeManagement.Entities;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _repo;
        public RoleService(IRoleRepository repo) 
        {
            _repo = repo; 
        }

        public async Task<IEnumerable<RoleResponseDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(r => new RoleResponseDto 
            {
                Id = r.Id, 
                Name = r.Name 
            });
        }

        public async Task<RoleResponseDto?> GetByIdAsync(int id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r == null) return null;

            return new RoleResponseDto
            {
                Id = r.Id,
                Name = r.Name
            };
        }

        public async Task AddAsync(RoleRequestDto dto)
        {
            await _repo.AddAsync(new Role
            {
                Name = dto.Name,
                EmployeeRoles = new List<EmployeeRole>()
            });
        }

        public async Task UpdateAsync(int id, RoleRequestDto dto)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r == null) return;
            r.Name = dto.Name;
            await _repo.UpdateAsync(r);
        }

        public async Task DeleteAsync(int id)
        { 
            await _repo.DeleteAsync(id);
        }
    }
}
