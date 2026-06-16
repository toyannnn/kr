// Models/DTOs/RegisterDto.cs
using System.ComponentModel.DataAnnotations;

namespace PhotoCenter.Api.Models.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "ФИО обязательно для заполнения")]
        [MaxLength(100, ErrorMessage = "ФИО не должно превышать 100 символов")]
        public required string FullName { get; set; }
        
        [Required(ErrorMessage = "Логин обязателен для заполнения")]
        [MaxLength(50, ErrorMessage = "Логин не должен превышать 50 символов")]
        public required string Login { get; set; }
        
        [Required(ErrorMessage = "Пароль обязателен для заполнения")]
        [MinLength(4, ErrorMessage = "Пароль должен содержать минимум 4 символа")]
        public required string Password { get; set; }
        
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public string? Email { get; set; }
        
        [Phone(ErrorMessage = "Некорректный формат телефона")]
        public string? Phone { get; set; }
        
        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        public string? ConfirmPassword { get; set; }
    }
}