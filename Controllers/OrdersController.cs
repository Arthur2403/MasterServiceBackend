using System.Security.Claims;
using ExamBackend.DTOs;
using ExamBackend.Models;
using ExamBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponseDto>> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _orderService.CreateOrderAsync(dto, userId);

        if (!result.IsSuccess)
        {
            return result.Error switch
            {
                OrderServiceError.NotFound => NotFound(new { message = result.Message ?? "Service not found" }),
                OrderServiceError.BadRequest => BadRequest(new { message = result.Message ?? "Invalid request" }),
                _ => BadRequest()
            };
        }

        return CreatedAtAction(nameof(GetOrderById), new { id = result.Data!.Id }, result.Data);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetAllOrders([FromQuery] OrderStatus? status = null)
    {
        var orders = await _orderService.GetAllOrdersAsync(status);
        return Ok(orders);
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetMyOrders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var orders = await _orderService.GetMyOrdersAsync(userId);
        return Ok(orders);
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponseDto>> GetOrderById(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isAdmin = User.IsInRole("Admin");

        var result = await _orderService.GetOrderByIdAsync(id, userId, isAdmin);

        if (!result.IsSuccess)
        {
            return result.Error switch
            {
                OrderServiceError.NotFound => NotFound(),
                OrderServiceError.Forbidden => Forbid(),
                _ => BadRequest()
            };
        }

        return Ok(result.Data);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        var result = await _orderService.UpdateOrderStatusAsync(id, dto);

        if (!result.IsSuccess)
        {
            return NotFound();
        }

        return NoContent();
    }
}