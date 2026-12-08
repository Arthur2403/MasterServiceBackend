using System.ComponentModel.DataAnnotations;

namespace ExamBackend.DTOs
{
    public class CreateServiceDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Name has to be between 2 and 150 symbols")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description has to be lower than 1000 words")]
        public string? Description { get; set; }

        [Range(0, 100000000, ErrorMessage = "Price has to be positive")]
        public decimal BasePrice { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateServiceDto
    {
        [Required(ErrorMessage = "Name of service is required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Name has to be between 2 and 150 symbols")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description has to be lower than 1000 words")]
        public string? Description { get; set; }

        [Range(0, 100000000, ErrorMessage = "Price has to be positive")]
        public decimal BasePrice { get; set; }

        public bool IsActive { get; set; } = true;
    }
}