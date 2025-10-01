using EmployeeManagement.DTOs;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpGet("GetAllEmployee")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("GetEmployeeById{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var emp = await _service.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> Create(EmployeeRequestDto dto)
        {
            await _service.AddAsync(dto);
            return Ok();
        }

        [HttpPut("UpdateEmployeeById{id}")]
        public async Task<IActionResult> Update(int id, EmployeeUpdateRequestDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok();
        }

        [HttpDelete("DeleteEmployee{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }

        [HttpGet("GetEmployeeFullInfoById{id}")]
        public async Task<IActionResult> GetFullInfoById(int id)
        {
            var emp = await _service.GetEmployeeFullInfoAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }


        [HttpGet("GetEmployeeFullDetailLinq{id}")]
        public async Task<ActionResult<EmployeeFullInfoResponse>> GetEmployee(int id)
        {
            var result = await _service.GetEmployeeDetailsAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }


        [HttpGet("GetEmployeeByGroup{id}")]
        public async Task<ActionResult<EmployeeFullInfoResponse>> GetEmployeeDetail(int id)
        {
            var result = await _service.GetEmployeeDetailsByGroupAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }


        [HttpGet("Lambda")]
        public async Task<IActionResult> GetEmployeeLambda()
        {
            var employee = await _service.GetEmployeeWithDetailsLambdaAsync();
            if (!employee.Any()) return NotFound();
            return Ok(employee);
        }

        [HttpGet("LeftJoin")]
        public async Task<IActionResult> GetAllEmployeeLeftJoin()
        {
            var employee = await _service.GetEmployeeWithDetailsLeftJoinAsync();
            if (!employee.Any()) return NotFound();
            return Ok(employee);
        }


        [HttpGet("GetEmployeeFullDetailsById{id}")]
        public async Task<ActionResult<EmployeeFullInfoResponse>> GetEmployeeFullDetailsById(int id)
        {
            var result = await _service.GetEmployeeWithDetailsByIdLeftJoinAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("GetEmployeeFullDetailsByName{key}")]
        public async Task<ActionResult<EmployeeFullInfoResponse>> GetEmployeeFullDetailsByName(String key)
        {
            var result = await _service.GetEmployeeWithDetailsByNameLeftJoinAsync(key);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost("InsertUsingStoreProcedure")]
        public async Task<IActionResult> InsertCustomer([FromBody] CustomerRequest customer)
        {
            if (customer == null)
            {
                return BadRequest("Invalid customer data.");            
            }
           
                await _service.InsertCustomerAsync(customer);
                return Ok("Customer inserted successfully.");
         
             
        }
    }
}
