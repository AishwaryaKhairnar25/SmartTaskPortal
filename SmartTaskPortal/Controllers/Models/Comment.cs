using System.ComponentModel.DataAnnotations;

namespace SmartTaskPortal.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = "";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int TaskItemId { get; set; }

        public TaskItem? TaskItem { get; set; }
    }
}