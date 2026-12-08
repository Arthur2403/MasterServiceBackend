using ExamBackend.Data;
using ExamBackend.DTOs;
using ExamBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamBackend.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<OrderResult<OrderResponseDto>> CreateOrderAsync(CreateOrderDto dto, string? userId)
    {
        var service = await _context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == dto.ServiceId);

        if (service is null)
        {
            return OrderResult<OrderResponseDto>.Fail(OrderServiceError.NotFound, "Service not found");
        }

        if (!service.IsActive)
        {
            return OrderResult<OrderResponseDto>.Fail(OrderServiceError.BadRequest, "This service is inactive");
        }

        var order = new ServiceOrder
        {
            ServiceId = service.Id,
            UserId = userId,
            CustomerName = dto.CustomerName.Trim(),
            CustomerContact = dto.CustomerContact.Trim(),
            Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
            TotalPrice = service.BasePrice,
            Status = OrderStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        var response = new OrderResponseDto
        {
            Id = order.Id,
            ServiceId = service.Id,
            ServiceTitle = service.Title,
            TotalPrice = order.TotalPrice,
            CustomerName = order.CustomerName,
            CustomerContact = order.CustomerContact,
            Notes = order.Notes,
            Status = order.Status,
            CreatedAtUtc = order.CreatedAtUtc
        };

        return OrderResult<OrderResponseDto>.Success(response);
    }

    public async Task<IReadOnlyList<OrderResponseDto>> GetAllOrdersAsync(OrderStatus? status)
    {
        var query = _context.Orders
            .AsNoTracking()
            .Include(o => o.Service)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        return await query
            .OrderByDescending(o => o.CreatedAtUtc)
            .Select(o => MapToResponseDto(o))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<OrderResponseDto>> GetMyOrdersAsync(string userId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Service)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAtUtc)
            .Select(o => MapToResponseDto(o))
            .ToListAsync();
    }

    public async Task<OrderResult<OrderResponseDto>> GetOrderByIdAsync(int id, string? userId, bool isAdmin)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.Service)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
        {
            return OrderResult<OrderResponseDto>.Fail(OrderServiceError.NotFound);
        }

        if (!isAdmin && (string.IsNullOrEmpty(userId) || order.UserId != userId))
        {
            return OrderResult<OrderResponseDto>.Fail(OrderServiceError.Forbidden);
        }

        return OrderResult<OrderResponseDto>.Success(MapToResponseDto(order));
    }

    public async Task<OrderResult<bool>> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order is null)
        {
            return OrderResult<bool>.Fail(OrderServiceError.NotFound);
        }

        order.Status = dto.Status;
        await _context.SaveChangesAsync();

        return OrderResult<bool>.Success(true);
    }

    private static OrderResponseDto MapToResponseDto(ServiceOrder o) => new()
    {
        Id = o.Id,
        ServiceId = o.ServiceId,
        ServiceTitle = o.Service != null ? o.Service.Title : string.Empty,
        TotalPrice = o.TotalPrice,
        CustomerName = o.CustomerName,
        CustomerContact = o.CustomerContact,
        Notes = o.Notes,
        Status = o.Status,
        CreatedAtUtc = o.CreatedAtUtc
    };
}