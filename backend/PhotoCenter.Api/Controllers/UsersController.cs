// Controllers/UsersController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoCenter.Api.Data;
using PhotoCenter.Api.Models.Entities;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.SystemUsers
                .Select(u => new
                {
                    u.Id,
                    u.Login,
                    u.Role,
                    u.FullName,
                    u.Phone,
                    u.Email,
                    u.EmployeeId,
                    u.ClientId,
                    u.IsActive,
                    CreatedAt = u.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                    u.LastLoginAt
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.SystemUsers.FindAsync(id);
            if (user == null)
                return NotFound();

            return Ok(new
            {
                user.Id,
                user.Login,
                user.Role,
                user.FullName,
                user.Phone,
                user.Email,
                user.EmployeeId,
                user.ClientId,
                user.IsActive,
                CreatedAt = user.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                user.LastLoginAt
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Password) || string.IsNullOrWhiteSpace(dto.FullName))
                return BadRequest(new { message = "Логин, пароль и ФИО обязательны" });

            if (await _context.SystemUsers.AnyAsync(u => u.Login == dto.Login))
                return BadRequest(new { message = "Пользователь с таким логином уже существует" });

            var nameParts = dto.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var lastName = nameParts.Length > 0 ? nameParts[0] : "";
            var firstName = nameParts.Length > 1 ? nameParts[1] : "";
            var middleName = nameParts.Length > 2 ? nameParts[2] : "";

            var user = new SystemUser
            {
                Login = dto.Login,
                PasswordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto.Password)),
                Role = dto.Role ?? "employee",
                FullName = dto.FullName,
                Phone = dto.Phone ?? "",
                Email = dto.Email ?? "",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            if (dto.Role == "admin" || dto.Role == "employee")
            {
                var empRole = await _context.EmployeeRoles.FirstOrDefaultAsync(r => r.Name == "Сотрудник точки");
                if (empRole == null) empRole = await _context.EmployeeRoles.FirstOrDefaultAsync();

                var employee = new Employee
                {
                    LastName = lastName,
                    FirstName = firstName,
                    MiddleName = middleName,
                    Login = dto.Login,
                    PasswordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto.Password)),
                    RoleId = empRole?.Id ?? 1,
                    Phone = dto.Phone ?? "",
                    Email = dto.Email ?? "",
                    BranchId = 1,
                    HireDate = DateTime.UtcNow,
                    Status = "Активен",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();
                user.EmployeeId = employee.Id;
            }
            else
            {
                var client = new Client
                {
                    LastName = lastName,
                    FirstName = firstName,
                    MiddleName = middleName,
                    Phone = dto.Phone ?? "",
                    Email = dto.Email ?? "",
                    RoleId = 1,
                    RegistrationDate = DateTime.UtcNow,
                    DiscountCard = false,
                    PersonalDiscount = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Clients.Add(client);
                await _context.SaveChangesAsync();
                user.ClientId = client.Id;
            }

            _context.SystemUsers.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Пользователь создан", userId = user.Id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var user = await _context.SystemUsers.FindAsync(id);
            if (user == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.FullName))
                user.FullName = dto.FullName;
            if (!string.IsNullOrWhiteSpace(dto.Phone))
                user.Phone = dto.Phone;
            if (!string.IsNullOrWhiteSpace(dto.Email))
                user.Email = dto.Email;
            if (!string.IsNullOrWhiteSpace(dto.Role))
                user.Role = dto.Role;
            if (dto.IsActive.HasValue)
                user.IsActive = dto.IsActive.Value;
            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.PasswordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto.Password));

            await _context.SaveChangesAsync();

            return Ok(new { message = "Пользователь обновлён" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.SystemUsers.FindAsync(id);
            if (user == null)
                return NotFound();

            if (user.EmployeeId.HasValue)
            {
                var employee = await _context.Employees.FindAsync(user.EmployeeId.Value);
                if (employee != null)
                    _context.Employees.Remove(employee);
            }
            if (user.ClientId.HasValue)
            {
                var client = await _context.Clients.FindAsync(user.ClientId.Value);
                if (client != null)
                    _context.Clients.Remove(client);
            }

            _context.SystemUsers.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Пользователь удалён" });
        }
    }

    public class CreateUserDto
    {
        public string? Login { get; set; }
        public string? Password { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }

    public class UpdateUserDto
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public string? Password { get; set; }
        public bool? IsActive { get; set; }
    }
}
