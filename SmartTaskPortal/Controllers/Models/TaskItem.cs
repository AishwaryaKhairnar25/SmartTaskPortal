using System.ComponentModel.DataAnnotations;

namespace SmartTaskPortal.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string Priority { get; set; } = "Medium";

        public string Status { get; set; } = "Pending";

        public DateTime DueDate { get; set; }

        public int ProjectId { get; set; }

        public Project? Project { get; set; }
    }
}