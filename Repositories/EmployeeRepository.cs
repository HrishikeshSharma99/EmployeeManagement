using EmployeeManagement.Data;
using EmployeeManagement.DTOs;
using EmployeeManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Data;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace EmployeeManagement.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;

        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {

            return await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.EmployeeContacts)
                .Include(e => e.EmployeeRoles)
                    .ThenInclude(er => er.Role)
                .ToListAsync();
        }


        public async Task<Employee?> GetByIdAsync(int id)
        {
            var obj = await _context.Employees.Include(e => e.Department).Include(e => e.EmployeeContacts)
                                  .FirstOrDefaultAsync(e => e.Id == id);
            return (obj);
        }

        public async Task AddAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }
        public async Task<int> MaxEmployeeIdAsync()
        {
            return await _context.Employees.MaxAsync(e => (int?)e.Id) ?? 0;
        }
        public async Task UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var con = await _context.EmployeeContacts.FirstOrDefaultAsync(c => c.EmployeeId == id);
            var emp = await _context.Employees.FindAsync(id);
            if (emp != null && con != null)
            {
                _context.EmployeeContacts.Remove(con);
                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Employee?> GetEmployeeWithDetailsAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.EmployeeRoles)
                    .ThenInclude(er => er.Role)
                .Include(e => e.ProjectAssignments)
                    .ThenInclude(pa => pa.Project)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<EmployeeFullInfoResponse?> GetEmployeeWithDetailsLinqAsync(int id)
        {
            var query =
                from e in _context.Employees
                join d in _context.Departments on e.DepartmentId equals d.Id
                where e.Id == id
                select new EmployeeFullInfoResponse
                {

                    Id = e.Id,
                    FullName = e.FirstName + " " + e.LastName,
                    DepartmentName = d.Name,
                    Roles = (from er in _context.EmployeeRoles
                             join r in _context.Roles on er.RoleId equals r.Id
                             where er.EmployeeId == e.Id
                             select r.Name).ToList(),
                    Projects = (from pa in _context.ProjectAssignments
                                join p in _context.Projects on pa.ProjectId equals p.Id
                                where pa.EmployeeId == e.Id
                                select p.ProjectName).ToList()
                };

            return await query.FirstOrDefaultAsync();
        }


        public async Task<EmployeeFullInfoResponse?> GetEmployeeWithDetailsByGroupAsync(int id)
        {
            var employeeInfo = await (
                from e in _context.Employees
                join d in _context.Departments on e.DepartmentId equals d.Id
                join er in _context.EmployeeRoles on e.Id equals er.EmployeeId into erGroup
                from er in erGroup
                join r in _context.Roles on er.RoleId equals r.Id into roleGroup
                from r in roleGroup
                join pa in _context.ProjectAssignments on e.Id equals pa.EmployeeId into paGroup
                from pa in paGroup
                join p in _context.Projects on pa.ProjectId equals p.Id into projectGroup
                from p in projectGroup
                group new { e, r, p, d } by e.Id into g
                select new EmployeeFullInfoResponse
                {
                    Id = g.First().e.Id,
                    FullName = g.First().e.FirstName + " " + g.First().e.LastName,
                    DepartmentName = g.First().d.Name,
                    Roles = g.Where(x => x.r != null).Select(x => x.r.Name).Distinct().ToList(),
                    Projects = g.Where(x => x.p != null).Select(x => x.p.ProjectName).Distinct().ToList()
                }
                ).FirstOrDefaultAsync();

            return employeeInfo;
        }


        public async Task<IEnumerable<EmployeeFullInfoResponse>> GetEmployeeWithDetailsLambdaAsync()
        {


            var result = await _context.Employees
                .Join(_context.Departments,
                      e => e.DepartmentId,
                      d => d.Id,
                      (e, d) => new { e, d })
                .Join(_context.EmployeeRoles,
                      ed => ed.e.Id,
                      er => er.EmployeeId,
                      (ed, er) => new { ed.e, ed.d, er })
                .Join(_context.Roles,
                      edr => edr.er.RoleId,
                      r => r.Id,
                      (edr, r) => new { edr.e, edr.d, edr.er, r })
                .Join(_context.ProjectAssignments,
                      edrr => edrr.e.Id,
                      pa => pa.EmployeeId,
                      (edrr, pa) => new { edrr.e, edrr.d, edrr.r, edrr.er, pa })
                .Join(_context.Projects,
                      edrrpa => edrrpa.pa.ProjectId,
                      p => p.Id,
                      (edrrpa, p) => new
                      {
                          edrrpa.e.Id,
                          FullName = edrrpa.e.FirstName + " " + edrrpa.e.LastName,
                          DepartmentName = edrrpa.d.Name,
                          RoleName = edrrpa.r.Name,
                          p.ProjectName
                      })
                .ToListAsync();

            return result
                .GroupBy(x => new { x.Id, x.FullName, x.DepartmentName })
                .Select(g => new EmployeeFullInfoResponse
                {
                    Id = g.Key.Id,
                    FullName = g.Key.FullName,
                    DepartmentName = g.Key.DepartmentName,
                    Roles = g.Select(x => x.RoleName).Distinct().ToList(),
                    Projects = g.Select(x => x.ProjectName).Distinct().ToList()
                });

        }

        public async Task<IEnumerable<EmployeeFullInfoResponse>> GetEmployeeWithDetailsLeftJoinAsync()
        {
            var result = await _context.Employees
                .Join(_context.Departments,
                      e => e.DepartmentId,
                      d => d.Id,
                      (e, d) => new { e, d })
                .GroupJoin(_context.EmployeeRoles,
                      ed => ed.e.Id,
                      er => er.EmployeeId,
                      (ed, er) => new { ed.e, ed.d, er })
                .SelectMany(
                      x => x.er.DefaultIfEmpty(),
                      (x, er) => new { x.e, x.d, er })
                .GroupJoin(_context.Roles,
                      edr => edr.er != null ? edr.er.RoleId : (int?)null,
                      r => r.Id,
                      (edr, r) => new { edr.e, edr.d, edr.er, r })
                .SelectMany(
                      x => x.r.DefaultIfEmpty(),
                      (x, r) => new { x.e, x.d, x.er, r })
                .GroupJoin(_context.ProjectAssignments,
                      edrr => edrr.e.Id,
                      pa => pa.EmployeeId,
                      (edrr, pa) => new { edrr.e, edrr.d, edrr.er, edrr.r, pa })
                .SelectMany(
                      x => x.pa.DefaultIfEmpty(),
                      (x, pa) => new { x.e, x.d, x.er, x.r, pa })
                .GroupJoin(_context.Projects,
                      edrrpa => edrrpa.pa != null ? edrrpa.pa.ProjectId : (int?)null,
                      p => p.Id,
                      (edrrpa, p) => new { edrrpa.e, edrrpa.d, edrrpa.er, edrrpa.r, edrrpa.pa, p })
                .SelectMany(
                      x => x.p.DefaultIfEmpty(),
                      (x, p) => new
                      {
                          x.e.Id,
                          FullName = x.e.FirstName + " " + x.e.LastName,
                          DepartmentName = x.d.Name,
                          RoleName = x.r != null ? x.r.Name : "🥲🥲-NA-🥲🥲",
                          ProjectName = p != null ? p.ProjectName : "🥲🥲-NA-🥲🥲"
                      })
                .ToListAsync();

            var groupedResult = result
                .GroupBy(x => new { x.Id, x.FullName, x.DepartmentName })
                .Select(g => new EmployeeFullInfoResponse
                {
                    Id = g.Key.Id,
                    FullName = g.Key.FullName,
                    DepartmentName = g.Key.DepartmentName,
                    Roles = g.Select(x => x.RoleName).Distinct().ToList(),
                    Projects = g.Select(x => x.ProjectName).Distinct().ToList()
                });


            return groupedResult;
        }



        public async Task<EmployeeFullInfoResponse?> GetEmployeeWithDetailsByIdLeftJoinAsync(int id)
        {
            var result = await _context.Employees
                .Where(e => e.Id == id)
                .Join(_context.Departments,
                      e => e.DepartmentId,
                      d => d.Id,
                      (e, d) => new { e, d })
                .GroupJoin(_context.EmployeeRoles,
                      ed => ed.e.Id,
                      er => er.EmployeeId,
                      (ed, er) => new { ed.e, ed.d, er })
                .SelectMany(
                      x => x.er.DefaultIfEmpty(),
                      (x, er) => new { x.e, x.d, er })
                .GroupJoin(_context.Roles,
                      edr => edr.er != null ? edr.er.RoleId : (int?)null,
                      r => r.Id,
                      (edr, r) => new { edr.e, edr.d, edr.er, r })
                .SelectMany(
                      x => x.r.DefaultIfEmpty(),
                      (x, r) => new { x.e, x.d, x.er, r })
                .GroupJoin(_context.ProjectAssignments,
                      edrr => edrr.e.Id,
                      pa => pa.EmployeeId,
                      (edrr, pa) => new { edrr.e, edrr.d, edrr.er, edrr.r, pa })
                .SelectMany(
                      x => x.pa.DefaultIfEmpty(),
                      (x, pa) => new { x.e, x.d, x.er, x.r, pa })

                .GroupJoin(_context.Projects,
                      edrrpa => edrrpa.pa != null ? edrrpa.pa.ProjectId : (int?)null,
                      p => p.Id,
                      (edrrpa, p) => new { edrrpa.e, edrrpa.d, edrrpa.er, edrrpa.r, edrrpa.pa, p })
                .SelectMany(
                      x => x.p.DefaultIfEmpty(),
                      (x, p) => new
                      {
                          x.e.Id,
                          FullName = x.e.FirstName + " " + x.e.LastName,
                          DepartmentName = x.d.Name,
                          RoleName = x.r != null ? x.r.Name : "🥲🥲-NA-🥲🥲",
                          ProjectName = p != null ? p.ProjectName : "🥲🥲-NA-🥲🥲"
                      })
                .ToListAsync();

            var groupedResult = result
                .GroupBy(x => new { x.Id, x.FullName, x.DepartmentName })
                .Select(g => new EmployeeFullInfoResponse
                {
                    Id = g.Key.Id,
                    FullName = g.Key.FullName,
                    DepartmentName = g.Key.DepartmentName,
                    Roles = g.Select(x => x.RoleName).Distinct().ToList(),
                    Projects = g.Select(x => x.ProjectName).Distinct().ToList()
                })
                .FirstOrDefault();

            return groupedResult;
        }



        public async Task<IEnumerable<EmployeeFullInfoResponse?>> GetEmployeeWithDetailsByNameLeftJoinAsync(string keyword)
        {
            var result = await _context.Employees
                .Join(_context.Departments,
                      e => e.DepartmentId,
                      d => d.Id,
                      (e, d) => new { e, d })
                .GroupJoin(_context.EmployeeRoles,
                      ed => ed.e.Id,
                      er => er.EmployeeId,
                      (ed, er) => new { ed.e, ed.d, er })
                .SelectMany(
                      x => x.er.DefaultIfEmpty(),
                      (x, er) => new { x.e, x.d, er })
                .GroupJoin(_context.Roles,
                      edr => edr.er != null ? edr.er.RoleId : (int?)null,
                      r => r.Id,
                      (edr, r) => new { edr.e, edr.d, edr.er, r })
                .SelectMany(
                      x => x.r.DefaultIfEmpty(),
                      (x, r) => new { x.e, x.d, x.er, r })
                .GroupJoin(_context.ProjectAssignments,
                      edrr => edrr.e.Id,
                      pa => pa.EmployeeId,
                      (edrr, pa) => new { edrr.e, edrr.d, edrr.er, edrr.r, pa })
                .SelectMany(
                      x => x.pa.DefaultIfEmpty(),
                      (x, pa) => new { x.e, x.d, x.er, x.r, pa })
                .GroupJoin(_context.EmployeeContacts,
                       edrrpa => edrrpa.e.Id,
                       ec => ec.EmployeeId,
                       (edrrpa, ec) => new { edrrpa.e, edrrpa.d, edrrpa.er, edrrpa.r, edrrpa.pa, ec })
                .SelectMany(
                        x => x.ec.DefaultIfEmpty(),
                        (x, ec) => new { x.e, x.d, x.er, x.r, x.pa, ec })
                .GroupJoin(_context.Projects,
                      edrrpaec => edrrpaec.pa != null ? edrrpaec.pa.ProjectId : (int?)null,
                      p => p.Id,
                      (edrrpaec, p) => new { edrrpaec.e, edrrpaec.d, edrrpaec.er, edrrpaec.r, edrrpaec.pa, edrrpaec.ec, p })
                .SelectMany(
                      x => x.p.DefaultIfEmpty(),
                      (x, p) => new
                      {
                          x.e.Id,
                          FullName = x.e.FirstName + " " + x.e.LastName,
                          Email = x.ec != null ? x.ec.Email : null,
                          PhoneNo = x.ec != null ? x.ec.PhoneNo : null,
                          Address = x.ec != null ? x.ec.Address : null,
                          DepartmentName = x.d.Name,
                          RoleName = x.r != null ? x.r.Name : "🥲🥲-NA-🥲🥲",
                          ProjectName = p != null ? p.ProjectName : "🥲🥲-NA-🥲🥲"
                      })
                 .Where(x =>

                 x.FullName.ToLower().Contains(keyword.ToLower()) ||
                 x.DepartmentName.ToLower().Contains(keyword.ToLower()) ||
                 x.RoleName.ToLower().Contains(keyword.ToLower()) ||
                 x.ProjectName.ToLower().Contains(keyword.ToLower()))
                .ToListAsync();

            var groupedResult = result
                .GroupBy(x => new { x.Id, x.FullName, x.DepartmentName, x.Email })
                .Select(g => new EmployeeFullInfoResponse
                {
                    Id = g.Key.Id,
                    FullName = g.Key.FullName,
                    Email = g.Select(x => x.Email).FirstOrDefault() ?? "Not Found",
                    PhoneNo = g.Select(x => x.PhoneNo).FirstOrDefault() ?? "Not Found",
                    Address = g.Select(x => x.Address).FirstOrDefault() ?? "Not Found",
                    DepartmentName = g.Key.DepartmentName,
                    Roles = g.Select(x => x.RoleName).Distinct().ToList(),
                    Projects = g.Select(x => x.ProjectName).Distinct().ToList()
                })
                .ToList();

            return groupedResult;
        }

        public async Task InsertCustomerAsync(CustomerRequest customer)
        {
            var sql = "CALL insert_Customer({0}, {1}, {2}, {3}, {4}, {5})";

            await _context.Database.ExecuteSqlRawAsync(sql,
                customer.FirstName,
                customer.LastName,
                customer.DepartmentId,
                customer.Email,
                customer.Address,
                customer.PhoneNO
            );
        }
    }

}