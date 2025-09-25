using System.ComponentModel.DataAnnotations;

namespace Kanban.API.Models
{
    public class Card
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid ListId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Status { get; set; }

        public int Position { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

}

