using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Student_Management_System.Models
{
    /// <summary>
    /// Represents an administrator account persisted in the AdminUsers table via ASP.NET Core Identity.
    /// </summary>
    public class AdminUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(80)]
        public string Department { get; set; } = "Administration";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLoginAt { get; set; }
    }
}
