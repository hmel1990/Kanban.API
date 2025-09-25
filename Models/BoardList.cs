using System.ComponentModel.DataAnnotations;

namespace Kanban.API.Models
{
    public class BoardList
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid BoardId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public int Position { get; set; }
    }

}
