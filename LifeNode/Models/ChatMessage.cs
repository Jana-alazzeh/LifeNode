using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LifeNode.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        // The consultation this message belongs to
        [Required]
        public int ConsultationRequestId { get; set; }
        [ValidateNever]
        public ConsultationRequest ConsultationRequest { get; set; }

        // The user who sent the message (can be patient or doctor)
        [Required]
        public string SenderId { get; set; }
        [ValidateNever]
        public ApplicationUser Sender { get; set; }

        [Required]
        public string MessageContent { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
    }
}
