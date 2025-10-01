using EmployeeManagement.Data;
using EmployeeManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class ProjectAssignmentRepository : IProjectAssignmentRepository
    {
        private readonly AppDbContext _context;
        public ProjectAssignmentRepository(AppDbContext context) 
        {
            _context = context; 
        }

        public async Task<IEnumerable<ProjectAssignment>> GetAllAsync()
        { 
                var obj = await _context.ProjectAssignments.Include(pa => pa.Employee)
                                                .Include(pa => pa.Project)
                                                .ToListAsync();
                return (obj);
        }

        public async Task<ProjectAssignment?> GetByIdAsync(int id)
        { 
               var obj = await _context.ProjectAssignments.Include(pa => pa.Employee)
                                                .Include(pa => pa.Project)
                                                .FirstOrDefaultAsync(pa => pa.Id == id);
               return (obj);
        }

        public async Task AddAsync(ProjectAssignment pa) 
        {
            _context.ProjectAssignments.Add(pa); 
            await _context.SaveChangesAsync(); 
        }
        public async Task UpdateAsync(ProjectAssignment pa) 
        {
            _context.ProjectAssignments.Update(pa); 
            await _context.SaveChangesAsync(); 
        }
        public async Task DeleteAsync(int id)
        {
            var pa = await _context.ProjectAssignments.FindAsync(id);
            if (pa != null)
            {
                _context.ProjectAssignments.Remove(pa); 
                await _context.SaveChangesAsync(); 
            }
        }

        public async Task<IEnumerable<ProjectAssignment>> GetByIdAllAsync(int employeeId)
        {
            return await _context.ProjectAssignments
                .Include(pa => pa.Employee)
                    .ThenInclude(e => e.Department)
                .Include(pa => pa.Project)
                .Where(pa => pa.EmployeeId == employeeId)
                .ToListAsync();
        }
    }

}
