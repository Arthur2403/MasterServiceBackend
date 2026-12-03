namespace ExamBackend.Models
{
    public class Service
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal BasePrice { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
