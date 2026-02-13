using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LifeNode.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public string Message { get; set; }

        // النوع يحدد شكل الأيقونة واللون (e.g., "Approved", "NewRequest", "Urgent")
        [Required]
        public string NotificationType { get; set; }

        public bool IsRead { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Foreign key for the user who will see the notification
        [Required]
        public string UserId { get; set; }

        [ValidateNever]
        public ApplicationUser User { get; set; }

        // Optional: Link to the relevant request/item
        public string? LinkUrl { get; set; }
    }
}
