// Controllers/BranchesController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoCenter.Api.Data;
using PhotoCenter.Api.Models.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin")]
    public class BranchesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        
        public BranchesController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllBranches()
        {
            var branches = await _context.Branches
                .Include(b => b.Address)
                    .ThenInclude(a => a.Building)
                .Include(b => b.Address)
                    .ThenInclude(a => a.CityStreet)
                        .ThenInclude(cs => cs.City)
                .Include(b => b.Address)
                    .ThenInclude(a => a.CityStreet)
                        .ThenInclude(cs => cs.Street)
                .ToListAsync();
                
            var result = branches.Select(b => new
            {
                b.Id,
                b.Name,
                b.Type,
                Address = b.Address != null
                    ? $"{b.Address.CityStreet?.City?.Name ?? ""}, {b.Address.CityStreet?.Street?.Name ?? ""}, {b.Address.Building?.Name ?? ""}"
                    : "",
                b.Phone,
                b.Email,
                b.WorkingHours,
                OpenDate = b.OpenDate.ToString("yyyy-MM-dd"),
                Processor = "",
                b.Status
            }).ToList();
                
            return Ok(result);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBranchById(int id)
        {
            var branch = await _context.Branches
                .Include(b => b.Address)
                    .ThenInclude(a => a.Building)
                .Include(b => b.Address)
                    .ThenInclude(a => a.CityStreet)
                        .ThenInclude(cs => cs.City)
                .Include(b => b.Address)
                    .ThenInclude(a => a.CityStreet)
                        .ThenInclude(cs => cs.Street)
                .FirstOrDefaultAsync(b => b.Id == id);
                
            if (branch == null)
                return NotFound();
                
            return Ok(new
            {
                branch.Id,
                branch.Name,
                branch.Type,
                Address = branch.Address != null
                    ? $"{branch.Address.CityStreet?.City?.Name ?? ""}, {branch.Address.CityStreet?.Street?.Name ?? ""}, {branch.Address.Building?.Name ?? ""}"
                    : "",
                branch.Phone,
                branch.Email,
                branch.WorkingHours,
                OpenDate = branch.OpenDate.ToString("yyyy-MM-dd"),
                Processor = "",
                branch.Status
            });
        }
        
        [HttpPost]
        public async Task<IActionResult> CreateBranch([FromBody] CreateBranchDto dto)
        {
            // Поиск или создание города
            var city = await _context.Cities.FirstOrDefaultAsync(c => c.Name == dto.City);
            if (city == null)
            {
                city = new City { Name = dto.City };
                _context.Cities.Add(city);
                await _context.SaveChangesAsync();
            }
            
            // Поиск или создание улицы
            var street = await _context.Streets.FirstOrDefaultAsync(s => s.Name == dto.Street);
            if (street == null)
            {
                street = new Street { Name = dto.Street };
                _context.Streets.Add(street);
                await _context.SaveChangesAsync();
            }
            
            // Поиск или создание здания
            var building = await _context.Buildings.FirstOrDefaultAsync(b => b.Name == dto.Building);
            if (building == null)
            {
                building = new Building { Name = dto.Building };
                _context.Buildings.Add(building);
                await _context.SaveChangesAsync();
            }
            
            // Связь город-улица
            var cityStreet = await _context.CityStreets
                .FirstOrDefaultAsync(cs => cs.CityId == city.Id && cs.StreetId == street.Id);
            if (cityStreet == null)
            {
                cityStreet = new CityStreet { CityId = city.Id, StreetId = street.Id };
                _context.CityStreets.Add(cityStreet);
                await _context.SaveChangesAsync();
            }
            
            // Адрес
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.CityId == city.Id && a.StreetId == street.Id && a.BuildingId == building.Id);
            if (address == null)
            {
                address = new Address { CityId = city.Id, StreetId = street.Id, BuildingId = building.Id };
                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();
            }
            
            // Создание филиала
            var branch = new Branch
            {
                Name = dto.Name,
                CityId = city.Id,
                StreetId = street.Id,
                BuildingId = building.Id,
                OpenDate = DateTime.SpecifyKind(
                    DateTime.TryParse(dto.OpenDate, out var od) ? od : DateTime.UtcNow, DateTimeKind.Utc),
                Phone = dto.Phone,
                Email = dto.Email,
                WorkingHours = dto.WorkingHours,
                Status = "Активна"
            };
            
            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Филиал успешно создан", branchId = branch.Id });
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBranch(int id, [FromBody] UpdateBranchDto dto)
        {
            var branch = await _context.Branches.FindAsync(id);
            if (branch == null)
                return NotFound();
                
            branch.Name = dto.Name ?? branch.Name;
            branch.Phone = dto.Phone ?? branch.Phone;
            branch.Email = dto.Email ?? branch.Email;
            branch.WorkingHours = dto.WorkingHours ?? branch.WorkingHours;
            branch.Status = dto.Status ?? branch.Status;
            branch.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Филиал обновлен" });
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBranch(int id)
        {
            var branch = await _context.Branches
                .Include(b => b.Stores)
                .Include(b => b.Kiosks)
                .FirstOrDefaultAsync(b => b.Id == id);
                
            if (branch == null)
                return NotFound();
                
            if (branch.Stores.Any() || branch.Kiosks.Any())
            {
                return BadRequest(new { message = "Невозможно удалить филиал, так как к нему привязаны магазины или киоски" });
            }
            
            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Филиал удален" });
        }
    }
    
    public class CreateBranchDto
    {
        public string Name { get; set; } = "";
        public string City { get; set; } = "";
        public string Street { get; set; } = "";
        public string Building { get; set; } = "";
        public string? OpenDate { get; set; }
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