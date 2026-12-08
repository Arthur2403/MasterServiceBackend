namespace ExamBackend.Models
{
    public enum OrderStatus
    {
        Pending = 0,
        Confirmed = 1,
        Completed = 2,
        Cancelled = 3
    }

    public class ServiceOrder
    {
        public int Id { get; set; }

        public int ServiceId { get; set; }
        public Service? Service { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public string CustomerName { get; set; } = string.Empty;
        public string CustomerContact { get; set; } = string.Empty;
        public string? Notes { get; set; }

        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}