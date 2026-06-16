// Models/DTOs/CreateEmployeeDto.cs

namespace PhotoCenter.Api.Models.DTOs
{
    public class CreateEmployeeDto
    {
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string? MiddleName { get; set; }
        public string Login { get; set; } = "";
        public string Password { get; set; } = "12345";
        public string Role { get; set; } = "Сотрудник точки";
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? HireDate { get; set; }
        public int? BranchId { get; set; }
    }
}
