// Controllers/ServiceCategoriesController.cs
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
    public class ServiceCategoriesController : ControllerBase
    {
        private readonly IRepository<ServiceCategory> _repository;

        public ServiceCategoriesController(IRepository<ServiceCategory> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _repository.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        [Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> Create([FromBody] NameDescDto dto)
        {
            var item = new ServiceCategory { Name = dto.Name ?? "", Description = dto.Description ?? "" };
            var created = await _repository.AddAsync(item);
            return Ok(created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> Update(int id, [FromBody] NameDescDto dto)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            if (dto.Name != null) item.Name = dto.Name;
            if (dto.Description != null) item.Description = dto.Description;
            await _repository.UpdateAsync(item);
            return Ok(item);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            await _repository.DeleteAsync(item);
            return Ok(new { message = "Категория удалена" });
        }
    }

    public class NameDescDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
