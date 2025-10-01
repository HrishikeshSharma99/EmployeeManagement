using EmployeeManagement.Data;
using EmployeeManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _context;
        public ProjectRepository(AppDbContext context) { _context = context; }

        public async Task<IEnumerable<Project>> GetAllAsync() 
        { 
               var obj = await _context.Projects.ToListAsync();
                return (obj);
        }

        public async Task<Project?> GetByIdAsync(int id)
        { 
               var obj = await _context.Projects.FindAsync(id);
               return (obj);
        }
        public async Task AddAsync(Project project) 
        { 
            _context.Projects.Add(project); 
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Project project) 
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync(); 
        }
        public async Task DeleteAsync(int id)
        {
            var proj = await _context.Projects.FindAsync(id);
            if (proj != null) 
            { 
                _context.Projects.Remove(proj);
                await _context.SaveChangesAsync();
            }
        }
    }
}
