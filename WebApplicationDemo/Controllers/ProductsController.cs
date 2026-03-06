using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Domain.Interfaces;
using WebAPI.Domain.Models;
using WebAPI.Infrastructure;
using WebApplicationDemo.DTOs;

namespace WebApplicationDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController<T> : ControllerBase
    {
        private readonly IProductRepository<T> _productRepository;

        public ProductsController(IProductRepository<T> productRepository) 
        {
             _productRepository = productRepository;
        }

        [HttpGet]
        public IActionResult GetAll() 
        {
            return Ok(_productRepository.GetAll().Select(p => new ProductDto(p.Id, p.Name)));

        }

        [HttpGet("{id: int}")] 
        public IActionResult GetById(int id)
        {

            var product = _productRepository.GetProduct(id);
            ProductCostDto dto = new ProductCostDto(product.Id, product.Price);
            return Ok(dto);
        }

        [HttpPost]
        public IActionResult Create([FromBody] ProductCreateDto dto) 
        { 
            Product product = new Product() { Id = dto.Id, Name = dto.Name, Price = dto.Price, InStock = dto.InStock };

            _productRepository.CreateProduct(product);

            return CreatedAtAction(nameof(GetById), new {id = product.Id}, new ProductDto(product.Id, product.Name));
        }

        [HttpDelete("{id: int}")]
        public IActionResult DeleteById(int id)
        {

            _productRepository.DeleteProduct(id);

            ProductDeleteDto dto = new ProductDeleteDto(id);

            return Ok(dto);

        }

        [HttpPut]
        public IActionResult UpdateProduct([FromBody] ProductUpdateDto<T> dto)
        {

            _productRepository.UpdateProduct(dto.Id, dto.FieldToUpdate);

            return Ok(dto);
        }
    }
}
