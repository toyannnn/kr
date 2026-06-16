// Controllers/ServicesController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhotoCenter.Api.Models.Entities;
using PhotoCenter.Api.Repositories;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin,employee,client")]
    public class ServicesController : ControllerBase
    {
        private readonly IRepository<Service> _serviceRepository;
        
        public ServicesController(IRepository<Service> serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllServices()
        {
            var services = await _serviceRepository.GetAllAsync();
            return Ok(services);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetServiceById(int id)
        {
            var service = await _serviceRepository.GetByIdAsync(id);
            if (service == null)
                return NotFound();
            return Ok(service);
        }
        
        [HttpPost]
        [Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> CreateService([FromBody] ServiceDto dto)
        {
            var service = new Service
            {
                Name = dto.Name,
                Description = dto.Description ?? "",
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                TypeId = dto.TypeId
            };
            var created = await _serviceRepository.AddAsync(service);
            return Ok(created);
        }
        
        [HttpPut("{id}")]
        [Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> UpdateService(int id, [FromBody] ServiceDto dto)
        {
            var service = await _serviceRepository.GetByIdAsync(id);
            if (service == null)
                return NotFound();
            
            if (dto.Name != null) service.Name = dto.Name;
            if (dto.Description != null) service.Description = dto.Description;
            service.Price = dto.Price > 0 ? dto.Price : service.Price;
            service.UpdatedAt = System.DateTime.UtcNow;
            
            await _serviceRepository.UpdateAsync(service);
            return Ok(service);
        }
        
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _serviceRepository.GetByIdAsync(id);
            if (service == null)
                return NotFound();
            
            await _serviceRepository.DeleteAsync(service);
            return Ok(new { message = "Услуга удалена" });
        }
    }
    
    public class ServiceDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; } = 1;
        public int TypeId { get; set; } = 1;
    }
}
