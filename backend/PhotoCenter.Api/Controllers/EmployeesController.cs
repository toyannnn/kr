// Controllers/EmployeesController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoCenter.Api.Data;
using PhotoCenter.Api.Models.Entities;
using PhotoCenter.Api.Models.DTOs;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin")]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        
        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _context.Employees
                .Include(e => e.Role)
                .Include(e => e.Branch)
                .Select(e => new
                {
                    e.Id,
                    e.LastName,
                    e.FirstName,
                    e.MiddleName,
                    FullName = $"{e.LastName} {e.FirstName} {e.MiddleName}".Trim(),
                    e.Login,
                    Role = e.Role != null ? e.Role.Name : string.Empty,
                    e.Status,
                    e.Phone,
                    e.Email,
                    HireDate = e.HireDate.ToString("yyyy-MM-dd")
                })
                .ToListAsync();
                
            return Ok(employees);
        }
        
        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { message = "Данные сотрудника не предоставлены" });
            }
            
            if (string.IsNullOrWhiteSpace(dto.Login))
            {
                return BadRequest(new { message = "Логин обязателен" });
            }
            
            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { message = "Пароль обязателен" });
            }
            
            // Проверка уникальности логина
            if (await _context.Employees.AnyAsync(e => e.Login == dto.Login))
            {
                return BadRequest(new { message = "Сотрудник с таким логином уже существует" });
            }
            
            var role = await _context.EmployeeRoles.FirstOrDefaultAsync(r => r.Name == dto.Role);
            if (role == null)
            {
                return BadRequest(new { message = "Указанная роль не существует" });
            }
            
            var employee = new Employee
            {
                LastName = dto.LastName ?? string.Empty,
                FirstName = dto.FirstName ?? string.Empty,
                MiddleName = dto.MiddleName,
                Login = dto.Login,
                PasswordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto.Password)),
                RoleId = role.Id,
                Phone = dto.Phone ?? string.Empty,
                Email = dto.Email ?? string.Empty,
                BranchId = dto.BranchId ?? 1,
                HireDate = DateTime.TryParse(dto.HireDate, out var hireDate) ? hireDate : DateTime.UtcNow,
                Status = "Активен",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            
            // Создание пользователя системы для сотрудника
            var systemUser = new SystemUser
            {
                Login = dto.Login,
                PasswordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto.Password)),
                Role = "employee",
                FullName = $"{dto.LastName} {dto.FirstName} {dto.MiddleName}".Trim(),
                Phone = dto.Phone ?? string.Empty,
                Email = dto.Email ?? string.Empty,
                EmployeeId = employee.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            
            _context.SystemUsers.Add(systemUser);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Сотрудник успешно добавлен", employeeId = employee.Id });
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();
            
            if (!string.IsNullOrWhiteSpace(dto.Status))
                employee.Status = dto.Status;
            if (!string.IsNullOrWhiteSpace(dto.Role))
            {
                var role = await _context.EmployeeRoles.FirstOrDefaultAsync(r => r.Name == dto.Role);
                if (role != null)
                    employee.RoleId = role.Id;
            }
            if (dto.Phone != null)
                employee.Phone = dto.Phone;
            if (dto.Email != null)
                employee.Email = dto.Email;
            
            employee.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Сотрудник обновлён" });
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();
            
            var systemUser = await _context.SystemUsers.FirstOrDefaultAsync(u => u.EmployeeId == id);
            if (systemUser != null)
                _context.SystemUsers.Remove(systemUser);
            
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Сотрудник удалён" });
        }
    }
    
    public class UpdateEmployeeDto
    {
        public string? Status { get; set; }
        public string? Role { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}