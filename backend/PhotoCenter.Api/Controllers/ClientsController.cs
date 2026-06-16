// Controllers/ClientsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoCenter.Api.Data;
using PhotoCenter.Api.Models.Entities;
using PhotoCenter.Api.Models.DTOs;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClientsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        
        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        [Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> GetAllClients()
        {
            // Получаем клиентов вместе с их пользователями SystemUser
            var clients = await _context.Clients
                .Include(c => c.Role)
                .Select(c => new
                {
                    c.Id,
                    FullName = $"{c.LastName} {c.FirstName} {(c.MiddleName ?? "")}".Trim(),
                    // Login берем из SystemUser, связанного с клиентом
                    Login = _context.SystemUsers
                        .Where(u => u.ClientId == c.Id)
                        .Select(u => u.Login)
                        .FirstOrDefault() ?? string.Empty,
                    c.Phone,
                    c.Email,
                    RegistrationDate = c.RegistrationDate.ToString("yyyy-MM-dd"),
                    c.DiscountCard,
                    c.PersonalDiscount,
                    Role = c.Role != null ? c.Role.Name : "Любитель"
                })
                .ToListAsync();
                
            return Ok(clients);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientById(int id)
        {
            var client = await _context.Clients
                .Include(c => c.Role)
                .FirstOrDefaultAsync(c => c.Id == id);
                
            if (client == null)
                return NotFound();
                
            // Получаем логин из SystemUser
            var login = await _context.SystemUsers
                .Where(u => u.ClientId == id)
                .Select(u => u.Login)
                .FirstOrDefaultAsync() ?? string.Empty;
                
            return Ok(new
            {
                client.Id,
                FullName = $"{client.LastName} {client.FirstName} {(client.MiddleName ?? "")}".Trim(),
                Login = login,
                client.Phone,
                client.Email,
                RegistrationDate = client.RegistrationDate.ToString("yyyy-MM-dd"),
                client.DiscountCard,
                client.PersonalDiscount,
                Role = client.Role != null ? client.Role.Name : "Любитель"
            });
        }
        
        [HttpPut("{id}")]
        [Authorize(Roles = "admin,client")]
        public async Task<IActionResult> UpdateClient(int id, [FromBody] UpdateClientDto dto)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound();
                
            // Разделение ФИО
            if (!string.IsNullOrWhiteSpace(dto.FullName))
            {
                var nameParts = dto.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (nameParts.Length >= 2)
                {
                    client.LastName = nameParts[0];
                    client.FirstName = nameParts[1];
                    client.MiddleName = nameParts.Length > 2 ? nameParts[2] : null;
                }
            }
            
            client.Phone = dto.Phone ?? client.Phone;
            client.Email = dto.Email ?? client.Email;
            client.DiscountCard = dto.DiscountCard;
            client.PersonalDiscount = dto.PersonalDiscount ?? client.PersonalDiscount;
            client.UpdatedAt = DateTime.UtcNow;
            
            // Обновление роли клиента
            if (!string.IsNullOrEmpty(dto.Role))
            {
                var role = await _context.ClientRoles.FirstOrDefaultAsync(r => r.Name == dto.Role);
                if (role != null)
                {
                    client.RoleId = role.Id;
                }
            }
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Данные клиента обновлены" });
        }
    }
    
    public class UpdateClientDto
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public bool DiscountCard { get; set; }
        public decimal? PersonalDiscount { get; set; }
    }
}