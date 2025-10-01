using EmployeeManagement.DTOs;
using EmployeeManagement.Entities;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repo;
        public DepartmentService(IDepartmentRepository repo) 
        { 
            _repo = repo; 
        }

        public async Task<IEnumerable<DepartmentResponseDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(d => new DepartmentResponseDto 
            { 
                Id = d.Id, 
                Name = d.Name 
            })
                .OrderBy(d=> d.Id);
        }

        public async Task<DepartmentResponseDto?> GetByIdAsync(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            if (d == null) return null;
            return new DepartmentResponseDto 
            { 
                Id = d.Id, 
                Name = d.Name 
            };
        }

        public async Task AddAsync(DepartmentRequestDto dto)
        {
            await _repo.AddAsync(new Department
            {
                Name = dto.Name,
                Employees = new List<Employee>()
            });
        }

        public async Task UpdateAsync(int id, DepartmentRequestDto dto)
        {
            var d = await _repo.GetByIdAsync(id);
            if (d == null) return;
            d.Name = dto.Name;
            await _repo.UpdateAsync(d);
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
