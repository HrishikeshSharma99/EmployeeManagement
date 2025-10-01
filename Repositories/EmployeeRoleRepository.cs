using EmployeeManagement.Data;
using EmployeeManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class EmployeeRoleRepository : IEmployeeRoleRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRoleRepository(AppDbContext context) 
        {
            _context = context; 
        }

        public async Task<IEnumerable<EmployeeRole>> GetAllAsync()
        {
            return await _context.EmployeeRoles
                .Include(er => er.Employee)
                .Include(er => er.Role)
                .ToListAsync();
        }


        public async Task<EmployeeRole?> GetByIdAsync(int id)
        {
            var obj = await _context.EmployeeRoles
                .Include(er => er.Employee)
                .Include(er => er.Role)
                .FirstOrDefaultAsync(er => er.EmployeeId == id);
            return (obj);
        }

        public async Task<EmployeeRole?> GetByIdsAsync(int employeeId, int roleId)
        { 
                var obj =  await _context.EmployeeRoles.Include(er => er.Employee)
                                                .Include(er => er.Role)
                                                .FirstOrDefaultAsync(er => er.EmployeeId == employeeId && er.RoleId == roleId);
                return (obj);
        }

        public async Task AddAsync(EmployeeRole er) 
        {
            _context.EmployeeRoles.Add(er); 
            await _context.SaveChangesAsync(); 
        }

        public async Task DeleteAsync(int employeeId, int roleId)
        {
            var er = await _context.EmployeeRoles.FindAsync(employeeId, roleId);
            if (er != null) 
            {
                _context.EmployeeRoles.Remove(er);
                await _context.SaveChangesAsync(); 
            }
        }
    }
}
