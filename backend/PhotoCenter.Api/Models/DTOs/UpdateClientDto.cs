// Models/DTOs/UpdateClientDto.cs

namespace PhotoCenter.Api.Models.DTOs
{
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