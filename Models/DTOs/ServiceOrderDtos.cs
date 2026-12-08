using System.ComponentModel.DataAnnotations;
using ExamBackend.Models;

namespace ExamBackend.DTOs
{
    public class CreateOrderDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Choose correct service")]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "Write customer name")]
        [StringLength(120, MinimumLength = 2)]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Choose contact(email or phone number)")]
        [StringLength(150, MinimumLength = 3)]
        public string CustomerContact { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Notes { get; set; }
    }

    public class UpdateOrderStatusDto
    {
        [Required]
        public OrderStatus Status { get; set; }
    }

    public class OrderResponseDto
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public string ServiceTitle { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerContact { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}