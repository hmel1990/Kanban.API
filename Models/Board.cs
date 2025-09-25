using System.ComponentModel.DataAnnotations;

namespace Kanban.API.Models
{
    public class Board
    {
        [Key]
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
