// Models/DTOs/BranchDto.cs
using System;

namespace PhotoCenter.Api.Models.DTOs
{
    public class BranchDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string WorkingHours { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime OpenDate { get; set; }
        public int? ParentBranchId { get; set; }
        public string ParentBranchName { get; set; } = string.Empty;
    }
}