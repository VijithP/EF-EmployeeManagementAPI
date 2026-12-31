using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmployeeController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Employee
    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        var employees = await _context.Employees
            .AsNoTracking()
            .ToListAsync();

        

        return Ok(employees);
    }

    // GET: api/Employee/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var employee = await _context.Employees
            .FindAsync(id);


        if (employee == null)
            return NotFound("Employee not found");

        var existingDepartment = await _context.Departments.FirstOrDefaultAsync(d => d.Id == employee.DepartmentId);
        employee.Department = existingDepartment;

        return Ok(employee);
    }

      // POST: api/Employee
    [HttpPost]
    public async Task<IActionResult> CreateEmployee(Employee employee)
    {
        _context.Employees.Add(employee);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetEmployee),
            new { id = employee.Id },
            employee);
    }

    // PUT: api/Employee/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(
        int id, Employee employee)
    {
        if (id != employee.Id)
            return BadRequest("Employee ID mismatch");

        var existingEmployee = await _context.Employees
            .FindAsync(id);

        if (existingEmployee == null)
            return NotFound("Employee not found");

        existingEmployee.Name = employee.Name;
        existingEmployee.Email = employee.Email;
        existingEmployee.Salary = employee.Salary;
        existingEmployee.DepartmentId = employee.DepartmentId;

        await _context.SaveChangesAsync();

        return Ok(existingEmployee);
    }

    // DELETE: api/Employee/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await _context.Employees
            .FindAsync(id);

        if (employee == null)
            return NotFound("Employee not found");

        _context.Employees.Remove(employee);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}