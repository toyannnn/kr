// Models/DTOs/CreateBranchDto.cs

namespace PhotoCenter.Api.Models.DTOs
{
    public class CreateBranchDto
    {
        public required string Name { get; set; }
        public required string City { get; set; }
        public required string Street { get; set; }
        public required string Building { get; set; }
        public required string OpenDate { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? WorkingHours { get; set; }
    }
    
    public class UpdateBranchDto
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? WorkingHours { get; set; }
        public string? Status { get; set; }
    }
}