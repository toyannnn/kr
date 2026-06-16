// Models/DTOs/ClientResponseDto.cs
using System;

namespace PhotoCenter.Api.Models.DTOs
{
    public class ClientResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public bool DiscountCard { get; set; }
        public string Role { get; set; } = string.Empty;
        public decimal PersonalDiscount { get; set; }
    }
}