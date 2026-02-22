using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Floral_Wisdom.Models.Entities
{
    public class User : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string? FullName { get; set; }
    }
}
