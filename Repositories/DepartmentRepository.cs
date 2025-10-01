using EmployeeManagement.Data;
using EmployeeManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _context;
        public DepartmentRepository(AppDbContext context)
        {
            _context = context; 
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _context.Departments
                            .OrderBy(d => d.Id)
                            .ToListAsync();
        }
        public async Task<Department?> GetByIdAsync(int id)
        {
                var obj = await _context.Departments.FindAsync(id);
            return (obj);
        }
        public async Task AddAsync(Department department) 
        { 
            _context.Departments.Add(department); 
            await _context.SaveChangesAsync(); 
        }
        public async Task UpdateAsync(Department department) 
        { 
            _context.Departments.Update(department); 
            await _context.SaveChangesAsync(); 
        }
        public async Task DeleteAsync(int id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept != null) { _context.Departments.Remove(dept); await _context.SaveChangesAsync(); }
        }
    }
}
