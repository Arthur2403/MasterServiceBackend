using ExamBackend.DTOs;
using ExamBackend.Models;

namespace ExamBackend.Services;

public enum OrderServiceError
{
    None,
    NotFound,
    BadRequest,
    Forbidden
}

public record OrderResult<T>(
    T? Data = default,
    OrderServiceError Error = OrderServiceError.None,
    string? Message = null)
{
    public bool IsSuccess => Error == OrderServiceError.None;

    public static OrderResult<T> Success(T data) => new(data, OrderServiceError.None);
    public static OrderResult<T> Fail(OrderServiceError error, string? message = null) => new(default, error, message);
}

public interface IOrderService
{
    Task<OrderResult<OrderResponseDto>> CreateOrderAsync(CreateOrderDto dto, string? userId);
    Task<IReadOnlyList<OrderResponseDto>> GetAllOrdersAsync(OrderStatus? status);
    Task<IReadOnlyList<OrderResponseDto>> GetMyOrdersAsync(string userId);
    Task<OrderResult<OrderResponseDto>> GetOrderByIdAsync(int id, string? userId, bool isAdmin);
    Task<OrderResult<bool>> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto);
}