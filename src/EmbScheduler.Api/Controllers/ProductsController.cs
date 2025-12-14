using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using EmbScheduler.Core.Entities;
using EmbScheduler.Core.Interfaces;
using EmbScheduler.Api.DTOs;

namespace EmbScheduler.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductsController(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
    {
        var products = await _productRepository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ProductDto>>(products));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return NotFound();

        return Ok(_mapper.Map<ProductDto>(product));
    }

    [HttpGet("sku/{sku}")]
    public async Task<ActionResult<ProductDto>> GetBySku(string sku)
    {
        var product = await _productRepository.GetBySkuAsync(sku);
        if (product == null)
            return NotFound();

        return Ok(_mapper.Map<ProductDto>(product));
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetByCategory(string category, [FromQuery] int tenantId)
    {
        var products = await _productRepository.GetByCategoryAsync(tenantId, category);
        return Ok(_mapper.Map<IEnumerable<ProductDto>>(products));
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetActiveProducts([FromQuery] int tenantId)
    {
        var products = await _productRepository.GetActiveProductsAsync(tenantId);
        return Ok(_mapper.Map<IEnumerable<ProductDto>>(products));
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductDto createDto)
    {
        var product = _mapper.Map<Product>(createDto);
        var createdProduct = await _productRepository.AddAsync(product);

        var productDto = _mapper.Map<ProductDto>(createdProduct);
        return CreatedAtAction(nameof(GetById), new { id = productDto.Id }, productDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto updateDto)
    {
        var existingProduct = await _productRepository.GetByIdAsync(id);
        if (existingProduct == null)
            return NotFound();

        _mapper.Map(updateDto, existingProduct);
        await _productRepository.UpdateAsync(existingProduct);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return NotFound();

        await _productRepository.DeleteAsync(id);
        return NoContent();
    }
}
