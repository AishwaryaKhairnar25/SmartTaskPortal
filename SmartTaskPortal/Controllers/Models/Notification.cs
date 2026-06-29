using System.ComponentModel.DataAnnotations;

namespace SmartTaskPortal.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; } = "";

        [Required]
        public DateTime Date { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Unread";
    }
}