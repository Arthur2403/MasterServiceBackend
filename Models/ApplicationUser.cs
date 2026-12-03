using Microsoft.AspNetCore.Identity;

namespace ExamBackend.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
