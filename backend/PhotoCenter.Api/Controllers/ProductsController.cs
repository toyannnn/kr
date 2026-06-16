// Controllers/ProductsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoCenter.Api.Data;
using PhotoCenter.Api.Models.Entities;
using PhotoCenter.Api.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin,employee,client")]
    public class ProductsController : ControllerBase
    {
        private readonly IRepository<Product> _productRepository;
        private readonly ApplicationDbContext _context;
        
        public ProductsController(IRepository<Product> productRepository, ApplicationDbContext context)
        {
            _productRepository = productRepository;
            _context = context;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productRepository.GetAllAsync();
            return Ok(products);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }
        
        [HttpPost]
        [Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> CreateProduct([FromBody] ProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description ?? "",
                Price = dto.Price,
                Quantity = dto.Quantity,
                TypeId = dto.TypeId
            };
            var created = await _productRepository.AddAsync(product);
            return Ok(created);
        }
        
        [HttpPut("{id}")]
        [Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductDto dto)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            
            if (dto.Name != null) product.Name = dto.Name;
            if (dto.Description != null) product.Description = dto.Description;
            product.Price = dto.Price > 0 ? dto.Price : product.Price;
            product.Quantity = dto.Quantity >= 0 ? dto.Quantity : product.Quantity;
            if (dto.TypeId > 0) product.TypeId = dto.TypeId;
            product.UpdatedAt = System.DateTime.UtcNow;
            
            await _productRepository.UpdateAsync(product);
            return Ok(product);
        }
        
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            
            await _productRepository.DeleteAsync(product);
            return Ok(new { message = "Товар удалён" });
        }
    }
    
    public class ProductDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int TypeId { get; set; }
    }
}
