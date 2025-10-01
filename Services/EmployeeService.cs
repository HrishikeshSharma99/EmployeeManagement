using EmployeeManagement.DTOs;
using EmployeeManagement.Entities;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        public EmployeeService(IEmployeeRepository repo) 
        {
            _repo = repo; 
        }

        public async Task<IEnumerable<EmployeeResponseDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                FullName = e.FirstName + " " + e.LastName,
                DepartmentName = e.Department?.Name ?? "Unknown",
                Email = e.EmployeeContacts?.Email ?? "N/A", 
                PhoneNumber = e.EmployeeContacts?.PhoneNo ?? "N/A",
                Address = e.EmployeeContacts?.Address ?? "N/A"
            });
        }

        public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return null;
            return new EmployeeResponseDto 
            { 
                Id = e.Id, FullName = e.FirstName + " " + e.LastName, 
                DepartmentName = e.Department.Name,
                Email = e.EmployeeContacts?.Email ?? "N/A",
                PhoneNumber = e.EmployeeContacts?.PhoneNo ?? "N/A",
                Address = e.EmployeeContacts?.Address ?? "N/A"
            };
        }

        public async Task AddAsync(EmployeeRequestDto dto)

        {

            var maxEmployeeId = await _repo.MaxEmployeeIdAsync();
            int nextEmployeeId = maxEmployeeId + 1;
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DepartmentId = dto.DepartmentId,
                EmployeeContacts = dto.Contact != null ?  new EmployeeContacts
                {
                    Email = dto.Contact.Email,
                    Address = dto.Contact.Address,
                    PhoneNo = dto.Contact.PhoneNo,
                    EmployeeId = nextEmployeeId
                }:new EmployeeContacts { Email = ""} 
                    };
            await _repo.AddAsync(employee);

        }
        public async Task UpdateAsync(int id, EmployeeUpdateRequestDto dto)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null) return;

            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.DepartmentId = dto.DepartmentId;
            if (employee.EmployeeContacts != null && dto.ContactUpdate != null)
            {
                employee.EmployeeContacts.Email = dto.ContactUpdate.Email;
                employee.EmployeeContacts.Address = dto.ContactUpdate.Address;
                employee.EmployeeContacts.PhoneNo = dto.ContactUpdate.PhoneNo;
            }
            else if (employee.EmployeeContacts == null && dto.ContactUpdate != null)
            {
                employee.EmployeeContacts = new EmployeeContacts
                {
                    Email = dto.ContactUpdate.Email,
                    Address = dto.ContactUpdate.Address,
                    PhoneNo = dto.ContactUpdate.PhoneNo,
                    EmployeeId = id
                };
            }


            await _repo.UpdateAsync(employee);
        }



        public async Task DeleteAsync(int id)
        { 
            await _repo.DeleteAsync(id);
        }


        public async Task<EmployeeFullInfoResponse?> GetEmployeeFullInfoAsync(int id)
        {
            var e = await _repo.GetEmployeeWithDetailsAsync(id);
            if (e == null) return null;

            return new EmployeeFullInfoResponse
            {
                Id = e.Id,
                FullName = e.FirstName + " " + e.LastName,
                DepartmentName = e.Department?.Name ?? "Unknown",
                Roles = e.EmployeeRoles.Select(er => er.Role.Name).ToList(),
                Projects = e.ProjectAssignments.Select(pa => pa.Project.ProjectName).ToList()
            };
        }


        public async Task<EmployeeFullInfoResponse?> GetEmployeeDetailsAsync(int id)
        {
            return await _repo.GetEmployeeWithDetailsLinqAsync(id);
        }

        public async Task<EmployeeFullInfoResponse?> GetEmployeeDetailsByGroupAsync(int id)
        {
            return await _repo.GetEmployeeWithDetailsByGroupAsync(id);
        }

        public async Task<IEnumerable<EmployeeFullInfoResponse?>> GetEmployeeWithDetailsLambdaAsync()
        {
            var employees = await _repo.GetEmployeeWithDetailsLambdaAsync();    

            return employees;
        }

        public async Task<IEnumerable<EmployeeFullInfoResponse?>> GetEmployeeWithDetailsLeftJoinAsync()
        {
            var employees = await _repo.GetEmployeeWithDetailsLeftJoinAsync();

            return employees;
        }

        public async Task<EmployeeFullInfoResponse?> GetEmployeeWithDetailsByIdLeftJoinAsync(int id)
        {
            var employees = await _repo.GetEmployeeWithDetailsByIdLeftJoinAsync(id);

            return employees;
        }

        public async Task<IEnumerable<EmployeeFullInfoResponse?>> GetEmployeeWithDetailsByNameLeftJoinAsync(string Key)
        {
            var employees = await _repo.GetEmployeeWithDetailsByNameLeftJoinAsync(Key);

            return employees;
        }

        public async Task InsertCustomerAsync(CustomerRequest customer)
        {
            await _repo.InsertCustomerAsync(customer);
        }
    }
}
