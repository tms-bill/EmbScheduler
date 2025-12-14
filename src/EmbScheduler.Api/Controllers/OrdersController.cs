using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using EmbScheduler.Core.Entities;
using EmbScheduler.Core.Interfaces;
using EmbScheduler.Api.DTOs;

namespace EmbScheduler.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public OrdersController(IOrderRepository orderRepository, IProductRepository productRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll()
    {
        var orders = await _orderRepository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<OrderDto>>(orders));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null)
            return NotFound();

        return Ok(_mapper.Map<OrderDto>(order));
    }

    [HttpGet("order-number/{orderNumber}")]
    public async Task<ActionResult<OrderDto>> GetByOrderNumber(string orderNumber)
    {
        var order = await _orderRepository.GetByOrderNumberAsync(orderNumber);
        if (order == null)
            return NotFound();

        return Ok(_mapper.Map<OrderDto>(order));
    }

    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetByCustomerId(int customerId)
    {
        var orders = await _orderRepository.GetByCustomerIdAsync(customerId);
        return Ok(_mapper.Map<IEnumerable<OrderDto>>(orders));
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetByStatus(string status, [FromQuery] int tenantId)
    {
        var orders = await _orderRepository.GetByStatusAsync(tenantId, status);
        return Ok(_mapper.Map<IEnumerable<OrderDto>>(orders));
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto createDto)
    {
        var order = _mapper.Map<Order>(createDto);

        decimal totalAmount = 0;
        foreach (var item in order.OrderItems)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null)
                return BadRequest($"Product with ID {item.ProductId} not found");

            item.UnitPrice = product.Price;
            item.TotalPrice = item.UnitPrice * item.Quantity;
            totalAmount += item.TotalPrice;
        }

        order.TotalAmount = totalAmount;
        var createdOrder = await _orderRepository.AddAsync(order);

        var orderDto = _mapper.Map<OrderDto>(createdOrder);
        return CreatedAtAction(nameof(GetById), new { id = orderDto.Id }, orderDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDto updateDto)
    {
        var existingOrder = await _orderRepository.GetByIdAsync(id);
        if (existingOrder == null)
            return NotFound();

        _mapper.Map(updateDto, existingOrder);
        await _orderRepository.UpdateAsync(existingOrder);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null)
            return NotFound();

        await _orderRepository.DeleteAsync(id);
        return NoContent();
    }
}
