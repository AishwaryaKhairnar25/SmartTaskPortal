using System.ComponentModel.DataAnnotations;

namespace SmartTaskPortal.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Required]
        public string TeamName { get; set; } = "";

        public string Description { get; set; } = "";
    }
}