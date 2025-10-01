using EmployeeManagement.Data;
using EmployeeManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _context;
        public RoleRepository(AppDbContext context) { _context = context; }

        public async Task<IEnumerable<Role>> GetAllAsync()
        { 
               var obj = await _context.Roles.ToListAsync();
                return (obj);
        }
        public async Task<Role?> GetByIdAsync(int id)
        { 
               var obj = await _context.Roles.FindAsync(id);
                return (obj);
        }
        public async Task AddAsync(Role role) 
        {
            _context.Roles.Add(role); 
            await _context.SaveChangesAsync(); 
        }
        public async Task UpdateAsync(Role role) 
        {
            _context.Roles.Update(role);
            await _context.SaveChangesAsync(); 
        }
        public async Task DeleteAsync(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role != null) 
            { 
                _context.Roles.Remove(role);
                await _context.SaveChangesAsync(); 
            }
        }
    }
}
