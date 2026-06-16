// Models/DTOs/UserDto.cs
using System;

namespace PhotoCenter.Api.Models.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
    
    public class CreateUserDto
    {
        public required string Login { get; set; }
        public required string Password { get; set; }
        public required string Role { get; set; }
        public required string FullName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
    
    public class UpdateUserDto
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool? IsActive { get; set; }
    }
}