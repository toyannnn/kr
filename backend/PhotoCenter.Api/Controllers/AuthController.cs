// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PhotoCenter.Api.Data;
using PhotoCenter.Api.Models.Entities;
using PhotoCenter.Api.Models.DTOs;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        
        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (loginDto == null || string.IsNullOrWhiteSpace(loginDto.Login) || string.IsNullOrWhiteSpace(loginDto.Password))
            {
                return BadRequest(new { message = "Логин и пароль обязательны" });
            }
            
            var user = await _context.SystemUsers
                .FirstOrDefaultAsync(u => u.Login == loginDto.Login && u.IsActive);
                
            if (user == null || !VerifyPassword(loginDto.Password, user.PasswordHash ?? string.Empty))
            {
                return Unauthorized(new { message = "Неверный логин или пароль" });
            }
            
            // Обновление времени последнего входа
             user.LastLoginAt = DateTime.UtcNow;  // ← UtcNow!
            await _context.SaveChangesAsync();
            
            var token = GenerateJwtToken(user);
            
            return Ok(new
            {
                token,
                user = new
                {
                    user.Id,
                    user.Login,
                    user.Role,
                    user.FullName,
                    user.Phone,
                    user.Email
                }
            });
        }
        
        [HttpPost("register")]
public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
{
            if (registerDto == null)
            {
                return BadRequest(new { message = "Данные для регистрации не предоставлены" });
            }
            
            if (string.IsNullOrWhiteSpace(registerDto.FullName))
            {
                return BadRequest(new { message = "ФИО обязательно для заполнения" });
            }
            
            if (string.IsNullOrWhiteSpace(registerDto.Login))
            {
                return BadRequest(new { message = "Логин обязателен для заполнения" });
            }
            
            if (string.IsNullOrWhiteSpace(registerDto.Password))
            {
                return BadRequest(new { message = "Пароль обязателен для заполнения" });
            }
            
            // Проверка уникальности логина в SystemUser
            if (await _context.SystemUsers.AnyAsync(u => u.Login == registerDto.Login))
            {
                return BadRequest(new { message = "Пользователь с таким логином уже существует" });
            }
            
            // Разделение ФИО
            var nameParts = registerDto.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var lastName = nameParts.Length > 0 ? nameParts[0] : string.Empty;
            var firstName = nameParts.Length > 1 ? nameParts[1] : string.Empty;
            var middleName = nameParts.Length > 2 ? nameParts[2] : null;
            
            // Роль "Любитель" по умолчанию
            var clientRole = await _context.ClientRoles.FirstOrDefaultAsync(r => r.Name == "Любитель");
            if (clientRole == null)
            {
                // Создаем роль, если её нет
                clientRole = new ClientRole { Id = 1, Name = "Любитель", Description = "Обычный клиент", DefaultDiscount = 0 };
                _context.ClientRoles.Add(clientRole);
                await _context.SaveChangesAsync();
            }
            
            // ========== ВАЖНО: Client НЕ содержит Login и PasswordHash ==========
            var client = new Client
    {
        LastName = lastName,
        FirstName = firstName,
        MiddleName = middleName,
        Phone = registerDto.Phone ?? string.Empty,
        Email = registerDto.Email ?? string.Empty,
        RoleId = clientRole.Id,
        RegistrationDate = DateTime.UtcNow,
        DiscountCard = false,
        PersonalDiscount = 0,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
            
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            
            // Создание пользователя системы (здесь хранятся Login и Password)
            var systemUser = new SystemUser
    {
        Login = registerDto.Login,
        PasswordHash = HashPassword(registerDto.Password),
        Role = "client",
        FullName = registerDto.FullName,
        Phone = registerDto.Phone ?? string.Empty,
        Email = registerDto.Email ?? string.Empty,
        ClientId = client.Id,
        IsActive = true,
        CreatedAt = DateTime.UtcNow
    };
            
            _context.SystemUsers.Add(systemUser);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Регистрация успешна", userId = systemUser.Id });
        }
        
        private string GenerateJwtToken(SystemUser user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "default-key-32-chars-long!!!");
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Login ?? string.Empty),
                    new Claim(ClaimTypes.Role, user.Role ?? "client")
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        
        private string HashPassword(string password)
        {
            // В реальном проекте используйте BCrypt
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(password));
        }
        
        private bool VerifyPassword(string password, string hash)
        {
            return hash == Convert.ToBase64String(Encoding.UTF8.GetBytes(password));
        }
    }
}